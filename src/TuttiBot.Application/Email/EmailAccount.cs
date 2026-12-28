using System.Text.Json;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Settings;
using TuttiBot.Domain;
using TuttiBot.Domain.Email;

namespace TuttiBot.Application.Email;

/// <summary>Keeps the mail settings, and the password only in the credential store. Everything the host mails goes through here.</summary>
public sealed class EmailAccount(ISettingStore settings, ISecretStore secrets, IMailSender mail)
{
    public EmailSettings? Settings =>
        settings.Get(SettingKeys.Email) is { } kept ? JsonSerializer.Deserialize<EmailSettings>(kept) : null;

    /// <param name="password">Blank for the kept one, which is used only for the server and user it was given for.</param>
    public void Save(string? server, int port, string? user, string? password, string? ownerAddress)
    {
        var wanted = new EmailSettings((server ?? "").Trim(), port, (user ?? "").Trim(), (ownerAddress ?? "").Trim());
        var same = Settings is { } old && (old.Server, old.User) == (wanted.Server, wanted.User);
        var errors = new Dictionary<string, string>();
        if (wanted.Server.Length > 253 || Uri.CheckHostName(wanted.Server) is UriHostNameType.Unknown)
        {
            errors["server"] = "Enter the server’s name, such as mail.example.com.";
        }

        if (port is < 1 or > 65535)
        {
            errors["port"] = "Enter a port from 1 to 65535. Most servers use 465 or 587.";
        }

        if (wanted.User.Length is 0 or > EmailAddress.MostLetters || wanted.User.Any(char.IsControl))
        {
            errors["user"] = "Enter the user name of your mail account.";
        }

        if (password?.Length > 1000 || password?.Any(char.IsControl) == true || (string.IsNullOrEmpty(password) && !same))
        {
            errors["password"] = "Enter the password of your mail account.";
        }

        if (!EmailAddress.IsOne(wanted.OwnerAddress))
        {
            errors["ownerAddress"] = "Enter an email address like name@example.com.";
        }

        if (errors.Count > 0)
        {
            throw new DomainException(errors);
        }

        if (!string.IsNullOrEmpty(password))
        {
            secrets.Set(SecretNames.MailPassword, password);
        }

        settings.Set(SettingKeys.Email, JsonSerializer.Serialize(wanted));
    }

    /// <exception cref="MailException">It was not sent, or that is unclear.</exception>
    public Task SendAsync(MailMessage message, CancellationToken cancellation)
    {
        var to = Settings ?? throw new DomainException("server", "Save the email settings first.");
        return mail.SendAsync(to, secrets.Get(SecretNames.MailPassword) ?? "", message, cancellation);
    }
}
