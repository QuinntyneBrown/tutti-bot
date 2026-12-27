namespace TuttiBot.Domain;

/// <summary>A value or a state change that the rules of the product refuse.</summary>
public sealed class DomainException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}
