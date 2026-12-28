namespace TuttiBot.Application.Email;

/// <summary>Why a message was not sent. Only <see cref="Unclear"/> leaves open whether it arrived.</summary>
public enum MailFailure
{
    Unreachable,
    NoTls,
    CertificateNotTrusted,
    SignInRefused,
    Refused,
    Unclear,
}
