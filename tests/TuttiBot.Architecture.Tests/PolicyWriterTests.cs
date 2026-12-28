using System.Reflection;
using TuttiBot.Application.Actions;
using TuttiBot.Host.Features.Policy;

namespace TuttiBot.Architecture.Tests;

public sealed class PolicyWriterTests
{
    // Traces to: L2-034
    [Fact]
    public void Only_the_owners_routes_can_change_the_policy()
    {
        Assert.Equal([typeof(PolicyService)], Takers(typeof(IPolicyWriter)));
        Assert.Empty(Takers(typeof(PolicyService)));
        var routes = SourceFiles.All("src").Where(file => File.ReadAllText(file).Contains("policy.Save(", StringComparison.Ordinal))
            .Select(Path.GetFileName).Order();
        Assert.Equal([$"{nameof(PolicyEndpoints)}.cs", $"{nameof(PolicyService)}.cs"], routes);
    }

    private static IEnumerable<Type> Takers(Type service) =>
        new[] { "TuttiBot.Domain", "TuttiBot.Application", "TuttiBot.Infrastructure", "TuttiBot.Host" }
            .SelectMany(name => Assembly.Load(name).GetTypes())
            .Where(type => type.GetConstructors().Any(made => made.GetParameters().Any(parameter => parameter.ParameterType == service)));
}
