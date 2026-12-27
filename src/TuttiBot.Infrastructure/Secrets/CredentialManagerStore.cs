using System.Text;
using TuttiBot.Application.Secrets;

namespace TuttiBot.Infrastructure.Secrets;

public sealed class CredentialManagerStore(ICredentialApi api) : ISecretStore
{
    private const int NotFound = 1168;
    private const int NoLogonSession = 1312;

    public string? Get(string name)
    {
        var result = api.Read(name, out var secret);
        return result == NotFound ? null : Check(result, Encoding.UTF8.GetString(secret));
    }

    public void Set(string name, string value) => Check(api.Write(name, Encoding.UTF8.GetBytes(value)), value);

    public void Delete(string name)
    {
        var result = api.Delete(name);
        Check(result == NotFound ? 0 : result, name);
    }

    private static T Check<T>(int result, T value) => result switch
    {
        0 => value,
        NoLogonSession => throw new SecretStoreUnavailableException(
            "Windows Credential Manager is not available in this sign-in session."),
        _ => throw new SecretStoreUnavailableException($"Windows Credential Manager refused the request (error {result})."),
    };
}
