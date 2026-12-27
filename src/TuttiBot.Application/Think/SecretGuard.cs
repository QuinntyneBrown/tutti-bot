using TuttiBot.Application.Secrets;
using TuttiBot.Domain;

namespace TuttiBot.Application.Think;

public sealed class SecretGuard(ISecretStore secrets)
{
    public List<PromptPart> Screen(IEnumerable<PromptPart> parts)
    {
        string?[] held;
        try { held = [secrets.Get(SecretNames.TuttiToken), secrets.Get(SecretNames.WhatsAppStateKey)]; }
        catch (SecretStoreUnavailableException e) { throw new DomainException("prompt", $"I didn’t answer: {e.Message}"); }

        var found = parts.ToLookup(p => held.Any(s => s?.Length > 0 && $"{p.Heading}\n{p.Text}".Contains(s)));
        return found[true].Any(p => p.Priority == 0)
            ? throw new DomainException("prompt", "I didn’t answer: a stored secret would reach the model.")
            : found[false].ToList();
    }
}
