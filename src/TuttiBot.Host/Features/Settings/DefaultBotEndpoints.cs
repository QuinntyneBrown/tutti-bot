using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Settings;
using TuttiBot.Domain;

namespace TuttiBot.Host.Features.Settings;

/// <summary>The owner chooses the bot that answers what names none (ADR 0023).</summary>
public sealed class DefaultBotEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/settings/default-bot", (DefaultBot chosen) => new { botId = chosen.Find()?.Id });
        routes.MapPut("/api/settings/default-bot", (DefaultBotRequest wanted, IBotStore bots, ISettingStore settings, ChangeFeed changes) =>
        {
            if (wanted.BotId is not { } id || bots.Find(id) is null)
            {
                throw new DomainException("botId", "Choose one of your bots.");
            }

            settings.Set(SettingKeys.DefaultBot, id.ToString());
            changes.Publish("bots");
            return new { botId = id };
        });
    }
}
