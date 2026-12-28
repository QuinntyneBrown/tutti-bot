using TuttiBot.Application.Email;

namespace TuttiBot.TestHost;

/// <summary>No network access, including when testing an account from the Channels screen.</summary>
public sealed class JourneyMailSender : IMailSender
{
    public Task SendAsync(EmailSettings settings, string password, MailMessage message, CancellationToken cancellation) =>
        settings.Server == "untrusted.example.com"
            ? throw new MailException(MailFailure.CertificateNotTrusted)
            : Task.CompletedTask;
}
