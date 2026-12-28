using System.Security.Cryptography;
using System.Text;
using TuttiBot.Application.Secrets;

namespace TuttiBot.Application.Engine;

/// <summary>
/// The secret with which Tutti signs the callback of one request. It is derived from a master secret in the
/// computer's secret store, so none is saved with the request.
/// </summary>
public sealed class CallbackSecret(ISecretStore secrets)
{
    private readonly Lock one = new();
    private byte[]? master;

    /// <exception cref="SecretStoreUnavailableException">The store cannot be used.</exception>
    public string For(Guid requestId) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Master(), Encoding.UTF8.GetBytes(requestId.ToString("N"))));

    private byte[] Master()
    {
        lock (one)
        {
            if (master is not null)
            {
                return master;
            }

            var saved = secrets.Get(SecretNames.CallbackMaster);
            if (saved is null)
            {
                saved = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
                secrets.Set(SecretNames.CallbackMaster, saved);
            }

            return master = Encoding.UTF8.GetBytes(saved);
        }
    }
}
