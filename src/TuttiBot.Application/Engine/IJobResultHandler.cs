using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Applies the ended requests of one purpose.</summary>
public interface IJobResultHandler
{
    RequestPurpose Purpose { get; }

    /// <summary>The JSON schema a succeeded job's output must fit, or null for unstructured output.</summary>
    string? OutputSchema { get; }

    /// <summary>Called until the handled time is saved, so it must be safe to repeat.</summary>
    void Handle(EngineRequest request);
}
