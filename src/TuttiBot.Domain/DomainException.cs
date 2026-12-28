namespace TuttiBot.Domain;

/// <summary>Values or a state change that the rules of the product refuse, with the fix for each field.</summary>
public sealed class DomainException(IReadOnlyDictionary<string, string> errors) : Exception(errors.Values.First())
{
    public DomainException(string field, string message) : this(new Dictionary<string, string> { [field] = message })
    {
    }

    public IReadOnlyDictionary<string, string> Errors { get; } = errors;
}
