using Xunit.Sdk;

namespace TuttiBot.Testing;

/// <summary>The test of one row of architecture section 10: <c>dotnet test --filter Category=FailureRow</c>.</summary>
[TraitDiscoverer("TuttiBot.Testing.CategoryDiscoverer", "TuttiBot.Testing")]
[AttributeUsage(AttributeTargets.Method)]
public sealed class FailureRowAttribute(string failure) : Attribute, ITraitAttribute
{
    /// <summary>The row, as the table names it.</summary>
    public string Failure { get; } = failure;
}
