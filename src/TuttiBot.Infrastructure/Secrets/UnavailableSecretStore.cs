using TuttiBot.Application.Secrets;

namespace TuttiBot.Infrastructure.Secrets;

/// <summary>
/// Stands until the Keychain and Credential Manager stores exist. It keeps nothing, and there is no file
/// fallback, so Tutti shows as not set up.
/// </summary>
public sealed class UnavailableSecretStore : ISecretStore
{
    private const string Why = "This version cannot keep secrets yet.";

    public string? Get(string name) => throw new SecretStoreUnavailableException(Why);

    public void Set(string name, string value) => throw new SecretStoreUnavailableException(Why);

    public void Delete(string name) => throw new SecretStoreUnavailableException(Why);
}
