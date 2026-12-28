namespace TuttiBot.Application.Email;

public sealed class MailException(MailFailure failure, Exception? cause = null) : Exception($"Mail was not sent: {failure}.", cause)
{
    public MailFailure Failure => failure;

    /// <summary>What the owner reads of it.</summary>
    public string Says(string server) => failure switch
    {
        MailFailure.NoTls => $"{server} didn’t offer TLS, and mail is never sent without it.",
        MailFailure.CertificateNotTrusted => $"{server} didn’t present a valid TLS certificate. Check the server name.",
        MailFailure.SignInRefused => $"{server} didn’t accept the user name and password.",
        MailFailure.Refused => $"{server} refused the message.",
        MailFailure.Unclear => $"The connection to {server} ended while it took the message, so it may have arrived.",
        _ => $"{server} didn’t answer. Check the server name and port.",
    };
}
