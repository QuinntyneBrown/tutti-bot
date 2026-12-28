using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Records;
using TuttiBot.Domain;
using TuttiBot.Domain.Records;

namespace TuttiBot.Host.Features.Records;

public sealed class RecordEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/records");
        group.MapGet("/{kind}", Browse);
        group.MapGet("/contacts/{id:guid}/events", (Guid id, IRecordStore store) =>
            store.Find(RecordType.Contact, id) is null ? Results.NotFound() : Results.Ok(store.EventsOf(id)));
        group.MapPost("/{kind}", (string kind, RecordEdit edit, IRecordStore store, IBotStore bots, DefaultBot first,
            TimeProvider clock, ChangeFeed changes) => Save(kind, null, edit, store, bots, first, clock, changes));
        group.MapPut("/{kind}/{id:guid}", (string kind, Guid id, RecordEdit edit, IRecordStore store, IBotStore bots, DefaultBot first,
            TimeProvider clock, ChangeFeed changes) => Save(kind, id, edit, store, bots, first, clock, changes));
        group.MapDelete("/{kind}/{id:guid}", (string kind, Guid id, DateTimeOffset writtenAt, IRecordStore store, TimeProvider clock, ChangeFeed changes) =>
            Changed(store.TryDelete(TypeOf(kind), id, null, clock.GetUtcNow(), writtenAt), changes));
        group.MapPost("/{id:guid}/confirm", (string kind, Guid id, DateTimeOffset writtenAt, IRecordStore store, ChangeFeed changes) =>
            Changed(store.Confirm(TypeOf(kind), id, writtenAt), changes));
    }

    private static RecordType TypeOf(string kind) => kind switch
    {
        "contacts" => RecordType.Contact,
        "entities" => RecordType.Entity,
        "life-events" => RecordType.Event,
        _ => throw new DomainException("kind", "Choose contacts, entities or life events."),
    };

    private static IResult Browse(string kind, string? search, int? offset, IRecordStore store, IBotStore bots, DefaultBot first)
    {
        if (search?.Length > 200 || offset is < 0)
        {
            throw new DomainException("search", "Use at most 200 characters and a nonnegative offset.");
        }

        var page = store.Browse(TypeOf(kind), search ?? "", offset ?? 0);
        var names = bots.List().ToDictionary(bot => bot.Id, bot => bot.Name);
        return Results.Ok(new
        {
            rows = page.Rows.Select(row => new
            {
                row.Id, row.WrittenAt, row.Source, row.FollowUp, row.Untrusted,
                writer = row.WrittenBy is { } bot ? names.GetValueOrDefault(bot, "Deleted bot") : "You",
                name = row switch { Contact c => c.Name, Entity e => e.Name, LifeEvent h => h.Title, _ => "" },
                notes = row switch { Contact c => c.Notes, LifeEvent h => h.Notes, _ => "" },
                kind = (row as Entity)?.Kind, date = (row as LifeEvent)?.Date,
                yearly = (row as LifeEvent)?.Yearly ?? false, contactIds = (row as LifeEvent)?.ContactIds ?? [],
            }),
            page.Remaining, bots = names, defaultBot = first.Find()?.Id, contacts = store.ContactNames(),
        });
    }

    private static IResult Save(string kind, Guid? id, RecordEdit edit, IRecordStore store, IBotStore bots,
        DefaultBot first, TimeProvider clock, ChangeFeed changes)
    {
        var type = TypeOf(kind);
        var values = edit.Values;
        if (RecordFields.TypeOf(values) != type || FieldRule.Refuse(values, RecordFields.Rules(type, true)) is not null
            || values.TryGetProperty("id", out _) || values.TryGetProperty("source", out _))
        {
            throw new DomainException("values", "Check the required fields, date and text lengths.");
        }

        var old = id is { } key ? store.Find(type, key) : null;
        if (id.HasValue && (old is null || old.WrittenAt != edit.WrittenAt))
        {
            return Results.Conflict();
        }

        if (type == RecordType.Event && RecordFields.ContactIds(values) is { Count: > 0 } ids && store.ContactNames(ids).Count != ids.Count)
        {
            throw new DomainException("contacts", "Choose existing contacts.");
        }

        FollowUp? follow = null;
        if (values.TryGetProperty("followUpOn", out var on) && RecordFields.Day(on) is { } day)
        {
            var chosen = edit.BotIds?.Distinct().ToArray() ?? [];
            if (chosen.Length == 0 && first.Find() is { } bot)
            {
                chosen = [bot.Id];
            }

            if (chosen.Length == 0 || chosen.Any(item => bots.Find(item) is null))
            {
                throw new DomainException("botIds", "Choose at least one bot for this follow-up.");
            }

            follow = new(day, chosen);
        }

        var now = clock.GetUtcNow();
        var record = RecordFields.Apply(type, old, values,
            new(id ?? Guid.NewGuid(), follow, null, old is { Untrusted: true } ? old.Source : "This app", now, old?.Untrusted ?? false));
        return Changed(store.TrySave(record, null, now, old?.WrittenAt), changes);
    }

    private static IResult Changed(bool saved, ChangeFeed changes)
    {
        if (!saved)
        {
            return Results.Conflict();
        }

        changes.Publish("records");
        return Results.NoContent();
    }
}
