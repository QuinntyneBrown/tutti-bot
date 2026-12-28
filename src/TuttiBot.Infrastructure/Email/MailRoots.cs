using System.Security.Cryptography.X509Certificates;

namespace TuttiBot.Infrastructure.Email;

/// <summary>
/// Certificates trusted beside those of the computer. The product has none and no setting adds one; a test adds the
/// certificate of its fake server here, because no test may touch the computer's trust store.
/// </summary>
public sealed class MailRoots
{
    public X509Certificate2Collection Extra { get; } = [];
}
