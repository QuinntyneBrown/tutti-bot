using System.Reflection;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Memory;

namespace TuttiBot.Architecture.Tests;

public sealed class BotScopeTests
{
    // Traces to: L2-020
    [Fact]
    public void Recall_takes_a_scope_and_never_a_bare_id()
    {
        var recalls = new[] { typeof(RecallService), typeof(IMemoryVectorIndex) }
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)).ToList();

        Assert.Equal(2, recalls.Count);
        Assert.All(recalls, method => Assert.Equal(typeof(BotScope), method.GetParameters()[0].ParameterType));
        Assert.All(recalls.SelectMany(method => method.GetParameters()), taken => Assert.NotEqual(typeof(Guid), taken.ParameterType));
        Assert.Empty(typeof(BotScope).GetConstructors());
    }

    // Traces to: L2-020
    [Fact]
    public void No_model_answer_or_request_body_makes_a_scope()
    {
        var makers = SourceFiles.All("src").Where(file => File.ReadAllText(file).Contains("new BotScope(", StringComparison.Ordinal)
                || File.ReadAllText(file).Contains("new Bots.BotScope(", StringComparison.Ordinal))
            .Select(Path.GetFileName).Order();

        // Each takes the ID from a stored row or from the bot that the route found.
        Assert.Equal(["ChatEndpoints.cs", "ComparisonService.cs", "MeetingService.cs", "MemoryEndpoints.cs", "RecallSection.cs", "RecordSource.cs"], makers);
    }
}
