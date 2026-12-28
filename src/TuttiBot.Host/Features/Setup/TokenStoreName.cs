namespace TuttiBot.Host.Features.Setup;

/// <summary>What the owner knows the credential store of this computer as.</summary>
internal static class TokenStoreName
{
    public static string Here { get; } =
        OperatingSystem.IsMacOS() ? "the Keychain"
        : OperatingSystem.IsWindows() ? "Windows Credential Manager"
        : "the credential store";
}
