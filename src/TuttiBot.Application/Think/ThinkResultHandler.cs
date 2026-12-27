using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Think;

/// <summary>Resumes the wake-up that waits for a thinking step; the wake-up saves what the answer says.</summary>
public sealed class ThinkResultHandler(RequestSignals signals) : IJobResultHandler
{
    public RequestPurpose Purpose => RequestPurpose.Think;

    public string? OutputSchema => ThinkSchema.Json;

    public void Handle(EngineRequest request) => signals.Ended(request.Id);
}
