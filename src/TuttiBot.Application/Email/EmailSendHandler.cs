using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Secrets;
using TuttiBot.Domain;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Email;

/// <summary>Sends exactly the content it is given, from the host and never from a job (L2-039).</summary>
public sealed class EmailSendHandler(EmailAccount account, IActionFiles files, OutsideActions outside) : IActionHandler
{
    public string Kind => EmailSendKind.Name;

    public string What => "The email";

    /// <summary>One whose attempt began is never sent again, whoever asks.</summary>
    public bool SafeToRepeat => true;

    public void Execute(BotAction action) => outside.Do(action, What, cancellation => SendAsync(action, cancellation));

    private async Task SendAsync(BotAction action, CancellationToken cancellation)
    {
        using var values = JsonDocument.Parse(action.Values);
        var email = new EmailSend(values.RootElement);
        try
        {
            var message = new MailMessage(email.To, email.Subject, email.Body)
            {
                Attachments = [.. action.Files.Select(file => new MailAttachment(file.Name, files.Read(action.Id, file)))],
            };
            await account.SendAsync(message, cancellation);
        }
        catch (MailException failure)
        {
            throw new OutsideException(failure.Says(account.Settings!.Server), failure.Failure == MailFailure.Unclear, failure);
        }
        catch (Exception before) when (before is DomainException or SecretStoreUnavailableException or IOException)
        {
            throw new OutsideException(before is DomainException ? "No email is set up. Set it up on Channels." : before.Message, unclear: false, before);
        }
    }
}
