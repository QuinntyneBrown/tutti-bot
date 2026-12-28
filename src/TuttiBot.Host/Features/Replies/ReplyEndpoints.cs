using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Wake;

namespace TuttiBot.Host.Features.Replies;

public sealed class ReplyEndpoints : IEndpointModule
{
    private const int TextLength = 120;

    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapGet("/api/replies/latest", (IChatStore chats, IBotStore bots, IWakeStore wakes) =>
            chats.LatestReply() is { } reply && bots.Find(reply.BotId) is { } bot
                ? Results.Ok(new LatestReply(
                    reply.Id, bot.Id, bot.Name, Short(reply.Text),
                    wakes.OfReply(reply.Id)?.Changes.Select(change => change.Job).FirstOrDefault(job => job is not null)))
                : Results.Ok((LatestReply?)null));

    private static string Short(string text) => text.Length <= TextLength ? text : text[..(TextLength - 1)] + "…";
}
