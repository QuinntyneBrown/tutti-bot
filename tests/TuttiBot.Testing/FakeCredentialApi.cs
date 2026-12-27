using TuttiBot.Infrastructure.Secrets;

namespace TuttiBot.Testing;

public sealed class FakeCredentialApi : ICredentialApi
{
    private const int NotFound = 1168;

    public Dictionary<string, byte[]> Credentials { get; } = [];

    public int Error { get; set; }

    public int Read(string target, out byte[] secret)
    {
        secret = Credentials.GetValueOrDefault(target, []);
        return Error != 0 ? Error : Credentials.ContainsKey(target) ? 0 : NotFound;
    }

    public int Write(string target, byte[] secret)
    {
        if (Error == 0)
        {
            Credentials[target] = secret;
        }

        return Error;
    }

    public int Delete(string target) => Error != 0 ? Error : Credentials.Remove(target) ? 0 : NotFound;
}
