using System.Collections.Concurrent;
using TuttiBot.Application.Secrets;

namespace TuttiBot.Testing;

/// <summary>The credential store double: nothing reaches the Keychain or the Credential Manager.</summary>
public sealed class InMemorySecretStore : ISecretStore
{
    private readonly ConcurrentDictionary<string, string> secrets = new();

    public bool Available { get; set; } = true;

    public string? Get(string name)
    {
        Require();
        return secrets.GetValueOrDefault(name);
    }

    public void Set(string name, string value)
    {
        Require();
        secrets[name] = value;
    }

    public void Delete(string name)
    {
        Require();
        secrets.TryRemove(name, out _);
    }

    private void Require()
    {
        if (!Available)
        {
            throw new SecretStoreUnavailableException("The test credential store is switched off.");
        }
    }
}
