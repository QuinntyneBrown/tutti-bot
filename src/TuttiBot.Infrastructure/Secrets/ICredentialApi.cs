namespace TuttiBot.Infrastructure.Secrets;

/// <summary>The Credential Manager calls. Each answers 0 or the Windows error code.</summary>
public interface ICredentialApi
{
    int Read(string target, out byte[] secret);
    int Write(string target, byte[] secret);
    int Delete(string target);
}
