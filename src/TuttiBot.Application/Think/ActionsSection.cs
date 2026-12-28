using TuttiBot.Application.Actions;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Think;

/// <summary>Tells the model which kinds of action exist and the values each one takes.</summary>
public sealed class ActionsSection(IEnumerable<IActionKind> kinds) : IPromptSection
{
    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp) =>
        [new("The actions you can propose", string.Join('\n', kinds.Select(kind => $"{kind.Kind} {kind.Use}")))];
}
