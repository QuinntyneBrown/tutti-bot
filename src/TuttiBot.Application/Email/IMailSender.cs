namespace TuttiBot.Application.Email;

public interface IMailSender
{
    /// <summary>Sends over TLS or not at all.</summary>
    /// <exception cref="MailException">It was not sent, or that is unclear.</exception>
    Task SendAsync(EmailSettings settings, string password, MailMessage message, CancellationToken cancellation);
}
