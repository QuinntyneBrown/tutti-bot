namespace TuttiBot.Application.Secrets;

/// <summary>Tokens and passwords (L2-050). There is no file fallback.</summary>
public interface ISecretStore
{
    /// <exception cref="SecretStoreUnavailableException">The store cannot be used.</exception>
    string? Get(string name);

    void Set(string name, string value);

    void Delete(string name);
}
