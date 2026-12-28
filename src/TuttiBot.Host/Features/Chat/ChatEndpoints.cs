using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Chat;
using TuttiBot.Host.Security;

namespace TuttiBot.Host.Features.Chat;

public sealed class ChatEndpoints : IEndpointModule
{
    private const int PageSize = 50;

    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/bots/{botId:guid}/messages",
            (Guid botId, Guid? before, int? limit, IBotStore bots, IChatStore chats, ReplyStatus status) =>
            {
                if (bots.Find(botId) is not { } bot)
                {
                    return Results.NotFound();
                }

                var size = Math.Clamp(limit ?? PageSize, 1, PageSize);
                var page = chats.Page(new BotScope(bot.Id), before, size + 1);
                var items = page.Skip(Math.Max(0, page.Count - size)).Select(MessageView.Of).ToList();
                return Results.Ok(new TranscriptPage(items, page.Count > size, status.For(bot)));
            });
        routes.MapPost("/api/bots/{botId:guid}/messages",
            (Guid botId, NewMessage request, IBotStore bots, ReceiveMessage receive) =>
            {
                if (bots.Find(botId) is not { } bot)
                {
                    return Results.NotFound();
                }

                var receipt = receive.Handle(bot, request.Text!, MessageChannel.Ui);
                return Results.Accepted(value: MessageView.Of(receipt.Message));
            }).WithMetadata(BodyLimits.Message);
    }
}
