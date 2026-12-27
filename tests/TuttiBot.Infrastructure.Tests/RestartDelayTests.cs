using TuttiBot.Infrastructure.Channels;

namespace TuttiBot.Infrastructure.Tests;

public sealed class RestartDelayTests
{
    // Traces to: L2-046
    [Fact]
    public void Doubles_from_one_second_to_five_minutes_and_starts_over_after_ten_minutes_of_running()
    {
        var delay = new RestartDelay();

        var delays = Enumerable.Range(0, 11).Select(_ => delay.After(TimeSpan.Zero).TotalSeconds).ToList();

        Assert.Equal([1, 2, 4, 8, 16, 32, 64, 128, 256, 300, 300], delays);
        Assert.Equal(1, delay.After(TimeSpan.FromMinutes(10)).TotalSeconds);
    }
}
