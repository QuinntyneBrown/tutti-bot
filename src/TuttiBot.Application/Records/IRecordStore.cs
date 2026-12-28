using TuttiBot.Domain.Records;

namespace TuttiBot.Application.Records;

/// <summary>The records that every bot shares. No method takes SQL or a table's name (L2-024).</summary>
public interface IRecordStore
{
    Contact? FindContact(Guid id);

    /// <summary>The contacts whose name or notes hold the text, by name. An empty text matches all.</summary>
    Found<Contact> SearchContacts(string text);

    /// <summary>
    /// Adds the record or replaces the one with its ID, and marks the action that wrote it, if one did, as done, in
    /// one transaction. False, saving nothing, when that action no longer runs.
    /// </summary>
    bool TrySave(SharedRecord record, Guid? actionId, DateTimeOffset at);
}
