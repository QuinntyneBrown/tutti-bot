using TuttiBot.Application.Changes;
using TuttiBot.Application.Research;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Settings;
using TuttiBot.Domain;

namespace TuttiBot.Application.Engine;

/// <summary>Checks an address and token with Tutti and keeps them only when Tutti knows the client (L2-027).</summary>
public sealed class EngineConnection(
    IEngineClient engine,
    ISettingStore settings,
    ISecretStore secrets,
    EngineGate gate,
    EngineStatus status,
    EngineSender sender,
    ContainmentRecord containment,
    ChangeFeed changes)
{
    public string? Address => settings.Get(SettingKeys.EngineAddress);

    /// <summary>What Tutti calls this client.</summary>
    public string? ClientName => settings.Get(SettingKeys.EngineClientName);

    /// <param name="token">Null for the kept one, which is sent only to the address it was checked with.</param>
    public async Task<EngineClientInfo> ConnectAsync(string address, string? token, CancellationToken cancellation)
    {
        var uri = Parse(address);
        token = string.IsNullOrWhiteSpace(token) ? Kept(uri) : token.Trim();
        if (token is null)
        {
            throw new DomainException("token", "Paste the client token.");
        }

        if (token.Any(letter => letter is <= ' ' or > '~'))
        {
            throw new DomainException("token", "This isn’t a client token. Copy it again from Tutti.");
        }

        EngineClientInfo client;
        try
        {
            client = await engine.CheckClientAsync(uri, token, cancellation);
        }
        catch (EngineRefusedException)
        {
            throw new DomainException("address", "What answers at this address isn’t Tutti.");
        }

        if (uri.ToString() != Address)
        {
            containment.Clear();
        }

        secrets.Set(SecretNames.TuttiToken, token);
        settings.Set(SettingKeys.EngineAddress, uri.ToString());
        settings.Set(SettingKeys.EngineClientName, client.Name);
        gate.Open();
        status.Report(EngineState.Connected);
        sender.Resume();
        changes.Publish("health");
        return client;
    }

    private string? Kept(Uri address) =>
        address.ToString() == Address ? secrets.Get(SecretNames.TuttiToken) : null;

    private static Uri Parse(string address)
    {
        if (!Uri.TryCreate(address.Trim(), UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
            || uri.UserInfo.Length > 0)
        {
            throw new DomainException("address", "Enter Tutti’s address, such as https://localhost:7443.");
        }

        if (uri.Scheme == Uri.UriSchemeHttp && !uri.IsLoopback)
        {
            throw new DomainException("address", "Use https. Plain http works only for this computer.");
        }

        return new Uri(uri.GetLeftPart(UriPartial.Authority) + "/");
    }
}
