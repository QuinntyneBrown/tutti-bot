using TuttiBot.Domain.Actions;

namespace TuttiBot.Domain.Tests;

public sealed class ContentDigestTests
{
    private static readonly ActionContent Shown = new(
        "email.send", Guid.Parse("5f0a4b52-9d8c-4d3f-8a53-0e6f1f6f2f11"), """{"to":"a@shop.example","price":"10.00"}""",
        [new("offer.txt", 3, "aa"), new("terms.txt", 3, "bb")], """{"title":"Old"}""");

    public static TheoryData<string, ActionContent> Changed => new()
    {
        { "kind", Shown with { Kind = "message.owner" } },
        { "bot", Shown with { BotId = Guid.Empty } },
        { "recipient", Shown with { Values = """{"to":"b@shop.example","price":"10.00"}""" } },
        { "price", Shown with { Values = """{"to":"a@shop.example","price":"10.01"}""" } },
        { "another field", Shown with { Values = """{"to":"a@shop.example","price":"10.00","cc":"c"}""" } },
        { "bytes", Shown with { Files = [new("offer.txt", 3, "ac"), new("terms.txt", 3, "bb")] } },
        { "file name", Shown with { Files = [new("other.txt", 3, "aa"), new("terms.txt", 3, "bb")] } },
        { "no file", Shown with { Files = [] } },
        { "target", Shown with { Current = """{"title":"New"}""" } },
        { "no target", Shown with { Current = null } },
    };

    // Traces to: L2-036
    [Theory]
    [MemberData(nameof(Changed), DisableDiscoveryEnumeration = true)]
    public void Any_change_gives_another_digest(string what, ActionContent changed) =>
        Assert.True(ContentDigest.Of(Shown) != ContentDigest.Of(changed), what);

    // Traces to: L2-036
    [Fact]
    public void The_order_of_fields_and_files_and_the_spacing_do_not_count() => Assert.Equal(
        ContentDigest.Of(Shown),
        ContentDigest.Of(Shown with { Values = """{ "price": "10.00", "to": "a@shop.example" }""", Files = [.. Shown.Files.Reverse()] }));
}
