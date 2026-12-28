using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Think;

/// <summary>What the checks found. Text from outside is given as data, which taints the wake-up.</summary>
public sealed class ChangesSection : IPromptSection
{
    private const string Heading = "What changed since you last looked";

    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp) => wakeUp.Changes.SelectMany(change =>
        change.Outside is null
            ? new[] { new PromptPart(Heading, change.Text) }
            : [new PromptPart(Heading, change.Text), new PromptPart(Heading, change.Outside, 1, change.Source ?? "outside")]);
}
