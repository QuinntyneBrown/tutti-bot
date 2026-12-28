using System.Text.Json;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Meetings;

/// <summary>Applies finished Minutes jobs and reports invalid JSON failures without dropping input (L2-025, L2-060 AC4).</summary>
public sealed class MinutesResultHandler(MeetingService meetings) : IJobResultHandler
{
    public RequestPurpose Purpose => RequestPurpose.Minutes;

    public string? OutputSchema => MinutesSchema.Json;

    public void Handle(EngineRequest request)
    {
        if (request.BatchId is not { } meetingId)
        {
            return;
        }

        if (request.State != RequestState.Succeeded || string.IsNullOrWhiteSpace(request.Result))
        {
            meetings.ReportMinutesFailure(meetingId, "Minutes could not be written because the model returned invalid output.");
            return;
        }

        try
        {
            using var doc = JsonDocument.Parse(request.Result);
            var summary = doc.RootElement.TryGetProperty("summary", out var prop) ? prop.GetString() : null;
            if (string.IsNullOrWhiteSpace(summary))
            {
                meetings.ReportMinutesFailure(meetingId, "Minutes output was missing a summary.");
                return;
            }

            meetings.CompleteMinutes(meetingId, summary);
        }
        catch (JsonException)
        {
            meetings.ReportMinutesFailure(meetingId, "Minutes could not be written because the model returned invalid JSON.");
        }
    }
}
