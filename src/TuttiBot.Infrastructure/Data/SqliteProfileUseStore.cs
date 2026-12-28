using TuttiBot.Application.Status;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteProfileUseStore(Database database) : IProfileUseStore
{
    public bool Misses(IReadOnlyList<RequestPurpose> purposes) =>
        Any(purposes, "state = 'Accepted' AND waiting_reason = 'missing-capabilities'");

    public bool Ran(IReadOnlyList<RequestPurpose> purposes) => Any(purposes, "started_at IS NOT NULL");

    // The names of an enumeration, not input.
    private bool Any(IReadOnlyList<RequestPurpose> purposes, string condition) => database.Query(
        $"SELECT 1 FROM engine_requests WHERE purpose IN ('{string.Join("', '", purposes)}') AND {condition} LIMIT 1",
        row => row.GetInt32(0)).Count > 0;
}
