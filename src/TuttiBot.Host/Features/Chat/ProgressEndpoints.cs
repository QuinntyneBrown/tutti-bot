using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Host.Features.Chat;

public sealed class ProgressEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapPost("/api/bots/{botId:guid}/progress", (Guid botId, IBotStore bots, ProgressReport report) =>
            bots.Find(botId) is { } bot
                ? Results.Ok(MessageView.Of(report.Answer(bot.Id, MessageChannel.Ui)))
                : Results.NotFound());
}
