using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using TuttiBot.Application.Email;

namespace TuttiBot.Infrastructure.Email;

/// <summary>Sends one message on a connection of its own. Nothing, not even the sign-in, leaves without valid TLS (L2-048).</summary>
public sealed class SmtpMailSender(MailRoots roots) : IMailSender
{
    private const int ImplicitTlsPort = 465;

    public async Task SendAsync(EmailSettings settings, string password, MailMessage message, CancellationToken cancellation)
    {
        using var mail = Compose(settings, message);
        using var client = new SmtpClient { Timeout = 30_000, ServerCertificateValidationCallback = Trusts };
        try
        {
            await client.ConnectAsync(settings.Server, settings.Port, SecurityOf(settings.Port), cancellation);
            await client.AuthenticateAsync(settings.User, password, cancellation);
        }
        catch (Exception failure)
        {
            throw new MailException(
                failure switch
                {
                    SslHandshakeException => MailFailure.CertificateNotTrusted,
                    // Also a server without any sign-in, which MailKit offers none on a plain connection.
                    NotSupportedException when !client.IsSecure => MailFailure.NoTls,
                    AuthenticationException or NotSupportedException => MailFailure.SignInRefused,
                    _ => MailFailure.Unreachable,
                }, failure);
        }

        try
        {
            await client.SendAsync(mail, cancellation);
        }
        catch (SmtpCommandException refused)
        {
            throw new MailException(MailFailure.Refused, refused);
        }
        catch (Exception lost) when (lost is IOException or SocketException or ProtocolException or OperationCanceledException or TimeoutException)
        {
            throw new MailException(MailFailure.Unclear, lost);
        }

        try
        {
            await client.DisconnectAsync(quit: true, cancellation);
        }
        catch (Exception)
        {
            // The server has the message.
        }
    }

    /// <summary>STARTTLS shall succeed on every port but the one that starts with TLS.</summary>
    public static SecureSocketOptions SecurityOf(int port) =>
        port == ImplicitTlsPort ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;

    private static MimeMessage Compose(EmailSettings settings, MailMessage message)
    {
        var body = new BodyBuilder { TextBody = message.Body };
        foreach (var file in message.Attachments)
        {
            body.Attachments.Add(file.Name, file.Content);
        }

        var mail = new MimeMessage { Subject = message.Subject, Body = body.ToMessageBody() };
        mail.From.Add(new MailboxAddress("Tutti Bot", settings.Sender));
        mail.To.Add(new MailboxAddress("", message.To));
        return mail;
    }

    /// <summary>The computer's own answer, or for a test the same checks with its roots: names and dates still count.</summary>
    private bool Trusts(object sender, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors errors)
    {
        if (errors != SslPolicyErrors.RemoteCertificateChainErrors || roots.Extra.Count == 0 || certificate is null)
        {
            return errors == SslPolicyErrors.None;
        }

        // One root at a time: those of two fake servers have the same name, and a chain takes the first of a name.
        return roots.Extra.Any(root =>
        {
            using var own = new X509Chain();
            own.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
            own.ChainPolicy.CustomTrustStore.Add(root);
            own.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
            return own.Build((X509Certificate2)certificate);
        });
    }
}
