using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

/// <summary>The records that every bot shares. No method takes SQL or a table's name (L2-024).</summary>
public interface IRecordStore
{
    Found<SharedRecord> Browse(RecordType type, string text, int offset);

    bool Confirm(RecordType type, Guid id, DateTimeOffset writtenAt);

    SharedRecord? Find(RecordType type, Guid id);

    /// <summary>The contacts whose name or notes hold the text, by name. An empty text matches all.</summary>
    Found<Contact> SearchContacts(string text);

    /// <summary>The entities whose name or kind holds the text, by name.</summary>
    Found<Entity> SearchEntities(string text);

    /// <summary>The life events that a contact is part of, by date.</summary>
    Found<LifeEvent> EventsOf(Guid contactId);

    /// <summary>The life events from one day to another, by date. A yearly one counts by its first date.</summary>
    Found<LifeEvent> EventsBetween(DateOnly from, DateOnly to);

    /// <summary>The records that can be followed up or happen in the range. A yearly event always can.</summary>
    IReadOnlyList<SharedRecord> Upcoming(DateOnly from, DateOnly to);

    /// <summary>The names of those of the contacts that exist, or of every contact for null.</summary>
    IReadOnlyDictionary<Guid, string> ContactNames(IReadOnlyCollection<Guid>? ids = null);

    /// <summary>The records that the bot follows up and whose first follow-up day is not after <paramref name="until"/>.</summary>
    IReadOnlyList<SharedRecord> FollowedBy(Guid botId, DateOnly until);

    /// <summary>
    /// Adds the record or replaces the one with its ID, and marks the action that wrote it, if one did, as done, in
    /// one transaction. False, saving nothing, when that action no longer runs.
    /// </summary>
    bool TrySave(SharedRecord record, Guid? actionId, DateTimeOffset at, DateTimeOffset? expected = null);

    /// <summary>Deletes the record and ends the action, as for <see cref="TrySave"/>. False when the record is gone.</summary>
    bool TryDelete(RecordType type, Guid id, Guid? actionId, DateTimeOffset at, DateTimeOffset? expected = null);
}
