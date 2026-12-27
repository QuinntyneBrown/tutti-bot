using System.Collections.Concurrent;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Testing;

/// <summary>Stands in for the research handler and keeps what it was given.</summary>
public sealed class RecordingResultHandler : IJobResultHandler
{
    public const string Schema =
        """{"type":"object","additionalProperties":false,"required":["summary"],"properties":{"summary":{"type":"string"}}}""";

    public ConcurrentQueue<EngineRequest> Handled { get; } = new();

    /// <summary>The request whose handling throws, until this is cleared.</summary>
    public Guid? FailFor { get; set; }

    public int Failures { get; private set; }

    public RequestPurpose Purpose => RequestPurpose.Research;

    public string? OutputSchema => Schema;

    public void Handle(EngineRequest request)
    {
        if (request.Id == FailFor)
        {
            Failures++;
            throw new InvalidOperationException("A synthetic handling failure.");
        }

        Handled.Enqueue(request);
    }
}
