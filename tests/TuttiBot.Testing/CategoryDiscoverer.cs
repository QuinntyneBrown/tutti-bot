using Xunit.Abstractions;
using Xunit.Sdk;

namespace TuttiBot.Testing;

public sealed class CategoryDiscoverer : ITraitDiscoverer
{
    public IEnumerable<KeyValuePair<string, string>> GetTraits(IAttributeInfo traitAttribute) =>
        [new("Category", ((IReflectionAttributeInfo)traitAttribute).Attribute is KeyTestAttribute ? "KeyTest" : "FailureRow")];
}
