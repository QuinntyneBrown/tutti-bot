namespace TuttiBot.Application.Email;

/// <summary>A message to one recipient, in plain text.</summary>
public sealed record MailMessage(string To, string Subject, string Body)
{
    public IReadOnlyList<MailAttachment> Attachments { get; init; } = [];
}
