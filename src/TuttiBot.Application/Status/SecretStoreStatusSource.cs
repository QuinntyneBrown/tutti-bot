using TuttiBot.Application.Secrets;

namespace TuttiBot.Application.Status;

/// <summary>Reports when the OS credential store is unavailable without writing plaintext secrets (L2-050 AC3).</summary>
public sealed class SecretStoreStatusSource(ISecretStore secrets) : IStatusSource
{
    public IEnumerable<SystemCondition> Read()
    {
        string? problem = null;
        try
        {
            _ = secrets.Get(SecretNames.TuttiToken);
        }
        catch (SecretStoreUnavailableException unavailable)
        {
            problem = unavailable.Message;
        }

        if (problem is not null)
        {
            yield return new(
                "secrets",
                ConditionTone.Danger,
                $"The credential store is unavailable: {problem} Secrets are not saved in plain text.",
                "Open health",
                "/health");
        }
    }
}
