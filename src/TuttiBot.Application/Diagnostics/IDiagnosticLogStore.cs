using TuttiBot.Domain.Diagnostics;

namespace TuttiBot.Application.Diagnostics;

public interface IDiagnosticLogStore
{
    void Record(string level, string message, Guid? botId = null, Guid? wakeUpId = null, Guid? actionId = null, Guid? jobId = null, DateTimeOffset? at = null);
    IReadOnlyList<DiagnosticLogEntry> Latest(int count = 100);
    int PruneOlderThan(DateTimeOffset cutoff);
}
