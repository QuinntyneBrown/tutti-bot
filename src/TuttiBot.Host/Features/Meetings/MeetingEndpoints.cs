using TuttiBot.Application.Bots;
using TuttiBot.Application.Meetings;

namespace TuttiBot.Host.Features.Meetings;

public sealed class MeetingEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/meetings");
        group.MapGet("/", (IMeetingStore store, IBotStore bots) =>
        {
            var names = bots.List().ToDictionary(b => b.Id, b => b.Name);
            return Results.Ok(store.List().Select(m => View(m, names, store.FindMinutes(m.Id) is not null)));
        });

        group.MapGet("/{id:guid}", (Guid id, IMeetingStore store, IBotStore bots) =>
        {
            var meeting = store.Find(id);
            if (meeting is null)
            {
                return Results.NotFound();
            }

            var names = bots.List().ToDictionary(b => b.Id, b => b.Name);
            return Results.Ok(new
            {
                meeting.Id,
                meeting.Title,
                state = meeting.State.ToString(),
                meeting.StartedAt,
                meeting.EndedAt,
                meeting.Untrusted,
                meeting.MinutesError,
                participants = meeting.Participants.Select(p => new
                {
                    p.BotId,
                    name = names.GetValueOrDefault(p.BotId, "Deleted bot"),
                    p.Position,
                    p.SkipReason,
                }),
                messages = store.Transcript(id).Select(msg => new
                {
                    msg.Id,
                    msg.BotId,
                    msg.Sender,
                    msg.Text,
                    msg.At,
                    msg.Untrusted,
                }),
                minutes = store.FindMinutes(id),
            });
        });

        group.MapPost("/", (StartMeetingRequest body, MeetingService meetings, IBotStore bots) =>
        {
            var created = meetings.Start(body.Title, body.BotIds ?? []);
            var names = bots.List().ToDictionary(b => b.Id, b => b.Name);
            return Results.Created($"/api/meetings/{created.Id}", View(created, names, false));
        });

        group.MapPost("/{id:guid}/messages", (Guid id, MeetingMessageRequest body, MeetingService meetings, IBotStore bots) =>
        {
            var updated = meetings.SendOwnerMessage(id, body.Text);
            var names = bots.List().ToDictionary(b => b.Id, b => b.Name);
            return Results.Ok(View(updated, names, false));
        });

        group.MapPost("/{id:guid}/end", (Guid id, MeetingService meetings, IBotStore bots, IMeetingStore store) =>
        {
            var updated = meetings.End(id);
            var names = bots.List().ToDictionary(b => b.Id, b => b.Name);
            return Results.Ok(View(updated, names, store.FindMinutes(id) is not null));
        });

        routes.MapGet("/api/minutes", (IMeetingStore store) => Results.Ok(store.AllMinutes()));
        routes.MapGet("/api/minutes/{id:guid}", (Guid id, IMeetingStore store) =>
            store.FindMinutes(id) is { } minutes ? Results.Ok(minutes) : Results.NotFound());
    }

    private static object View(Domain.Meetings.Meeting meeting, Dictionary<Guid, string> names, bool hasMinutes) => new
    {
        meeting.Id,
        meeting.Title,
        state = meeting.State.ToString(),
        meeting.StartedAt,
        meeting.EndedAt,
        meeting.Untrusted,
        meeting.MinutesError,
        hasMinutes,
        participants = meeting.Participants.Select(p => new
        {
            p.BotId,
            name = names.GetValueOrDefault(p.BotId, "Deleted bot"),
            p.Position,
            p.SkipReason,
        }),
    };
}
