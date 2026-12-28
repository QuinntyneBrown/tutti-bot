namespace TuttiBot.Application.Secrets;

public static class SecretNames
{
    public const string TuttiToken = "TuttiBot/tutti-token";

    /// <summary>Encrypts the sidecar's WhatsApp sign-in state.</summary>
    public const string WhatsAppStateKey = "TuttiBot/whatsapp-state-key";

    /// <summary>The secret of each Tutti callback is derived from it.</summary>
    public const string CallbackMaster = "TuttiBot/callback-master";

    public const string MailPassword = "TuttiBot/mail-password";

    /// <summary>None of these may reach a prompt.</summary>
    public static readonly IReadOnlyList<string> All = [TuttiToken, WhatsAppStateKey, CallbackMaster, MailPassword];
}
