using TuttiBot.Application.Secrets;
using TuttiBot.Domain;

namespace TuttiBot.Application.Think;

public sealed class SecretGuard(ISecretStore secrets)
{
    public List<PromptPart> Screen(IEnumerable<PromptPart> parts)
    {
        var held = Held();
        var found = parts.ToLookup(p => held.Any($"{p.Heading}\n{p.Text}".Contains));
        return found[true].Any(p => p.Priority == 0)
            ? throw new DomainException("prompt", "I didn’t answer: a stored secret would reach the model.")
            : found[false].ToList();
    }

    /// <exception cref="DomainException">The stored secrets cannot be read now.</exception>
    public bool Holds(string text) => Held().Any(text.Contains);

    /// <summary>Refuses a job prompt that holds a stored secret (L2-039).</summary>
    public void Check(string prompt)
    {
        if (Holds(prompt))
        {
            throw new DomainException("prompt", "I didn’t start that job: a stored secret would reach the model.");
        }
    }

    private List<string> Held()
    {
        try
        {
            return [.. SecretNames.All.Select(secrets.Get).OfType<string>().Where(secret => secret.Length > 0)];
        }
        catch (SecretStoreUnavailableException e)
        {
            throw new DomainException("prompt", $"I didn’t answer: {e.Message}");
        }
    }
}
