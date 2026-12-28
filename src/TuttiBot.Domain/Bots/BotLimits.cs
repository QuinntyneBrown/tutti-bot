using System.Globalization;

namespace TuttiBot.Domain.Bots;

/// <param name="RunningStallMinutes">How long a running job may be silent before it counts as stalled.</param>
/// <param name="QueuedStallMinutes">How long a job may wait in the queue before it counts as stalled.</param>
public sealed record BotLimits(
    int StepsPerWakeUp = 8, int DailyCalls = 200, int HeartbeatMinutes = 5, int RunningStallMinutes = 30, int QueuedStallMinutes = 10)
{
    /// <summary>The limits as the owner typed them; null stands for what is no number.</summary>
    /// <exception cref="DomainException">Names every field outside its range.</exception>
    public static BotLimits Create(double? stepsPerWakeUp, double? dailyCalls, double? heartbeatMinutes, double? runningStallMinutes, double? queuedStallMinutes)
    {
        var errors = new Dictionary<string, string>();
        var limits = new BotLimits(
            Within(nameof(stepsPerWakeUp), stepsPerWakeUp, 1, 20),
            Within(nameof(dailyCalls), dailyCalls, 0, 2000),
            Within(nameof(heartbeatMinutes), heartbeatMinutes, 1, 60),
            Within(nameof(runningStallMinutes), runningStallMinutes, 5, 240),
            Within(nameof(queuedStallMinutes), queuedStallMinutes, 1, 240));
        return errors.Count > 0 ? throw new DomainException(errors) : limits;

        int Within(string field, double? value, int least, int most)
        {
            if (value is { } number && number >= least && number <= most && number == Math.Floor(number))
            {
                return (int)number;
            }

            errors[field] = string.Create(CultureInfo.InvariantCulture, $"Enter a number from {least} to {most:N0}.");
            return least;
        }
    }
}
