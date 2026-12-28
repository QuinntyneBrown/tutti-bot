using Xunit.Sdk;

namespace TuttiBot.Testing;

/// <summary>One of the six tests of architecture section 11: <c>dotnet test --filter Category=KeyTest</c>.</summary>
[TraitDiscoverer("TuttiBot.Testing.CategoryDiscoverer", "TuttiBot.Testing")]
[AttributeUsage(AttributeTargets.Method)]
public sealed class KeyTestAttribute : Attribute, ITraitAttribute;
