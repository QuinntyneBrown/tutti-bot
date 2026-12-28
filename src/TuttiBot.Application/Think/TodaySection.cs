using System.Globalization;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Think;

/// <summary>The owner's date, without which the model cannot turn "next Friday" into a day.</summary>
public sealed class TodaySection(TimeProvider clock) : IPromptSection
{
    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp) =>
        [new("Today", clock.GetLocalNow().ToString("dddd yyyy-MM-dd", CultureInfo.InvariantCulture))];
}
