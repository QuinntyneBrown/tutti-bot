using TuttiBot.Application.Chat;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Think;

public sealed class OwnerSection(IChatStore chats) : IPromptSection
{
    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp) =>
        wakeUp.MessageId is { } id && chats.Find(new(bot.Id), id) is { } m
            ? [new("The owner's message", m.Text, Source: m.Untrusted ? $"{m.Channel} message" : null)]
            : [];
}
