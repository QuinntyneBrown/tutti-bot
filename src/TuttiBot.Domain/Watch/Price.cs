namespace TuttiBot.Domain.Watch;

/// <summary>An exact amount and its currency's three-letter code.</summary>
public sealed record Price(decimal Amount, string Currency)
{
    public const decimal Most = 1_000_000_000_000;

    public bool Valid => Amount is >= 0 and <= Most && Currency is { Length: 3 } && Currency.All(char.IsAsciiLetterUpper);

    public override string ToString() => FormattableString.Invariant($"{Amount:0.00##########} {Currency}");
}
