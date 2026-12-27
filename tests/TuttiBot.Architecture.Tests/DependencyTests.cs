using System.Reflection;

namespace TuttiBot.Architecture.Tests;

public sealed class DependencyTests
{
    // Traces to: L2-073
    [Theory]
    [InlineData("TuttiBot.Domain")]
    [InlineData("TuttiBot.Application", "TuttiBot.Domain")]
    [InlineData("TuttiBot.Infrastructure", "TuttiBot.Application", "TuttiBot.Domain")]
    public void Dependencies_point_inwards(string project, params string[] allowed)
    {
        var used = Assembly.Load(project).GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name.StartsWith("TuttiBot.", StringComparison.Ordinal));

        Assert.Empty(used.Except(allowed));
    }
}
