using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Records;
using TuttiBot.Domain.Records;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class DueContextTests : HostTest
{
    // Traces to: L2-009
    [Fact]
    public async Task A_birthday_in_13_days_is_in_the_prompt_and_one_in_15_is_not()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var today = DateOnly.FromDateTime(host.Clock.GetLocalNow().DateTime);
        Save(host, Birthday("Nana’s birthday", today.AddDays(13).AddYears(-70)));
        Save(host, Birthday("Theo’s birthday", today.AddDays(15).AddYears(-8)));
        Save(host, new Entity(Guid.NewGuid(), "Harbour Brokers", "Car insurance", new(today.AddDays(14), [bot]), null, "This app", default));
        Save(host, new Entity(Guid.NewGuid(), "Elm Park Primary", "School", new(today.AddDays(15), [bot]), null, "This app", default));

        var prompt = await PromptAsync(host, bot, "Hello");

        var due = Section(prompt, "Due in the next 14 days");
        Assert.Matches($"(?s){today.AddDays(13):yyyy-MM-dd} - .*Nana’s birthday.*{today.AddDays(14):yyyy-MM-dd} - .*Harbour Brokers", due);
        Assert.DoesNotContain("Theo", prompt);
        Assert.DoesNotContain("Elm Park", prompt);
        Assert.Contains($"## Today\n{today:dddd yyyy-MM-dd}", prompt);
    }

    // Traces to: L2-009, L2-062
    [Fact]
    public async Task A_named_contact_is_in_the_prompt_also_after_a_restart_and_with_none_nothing_is_added()
    {
        Guid bot;
        string before;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            Save(first, Contact("Nana Ifeoma", "Likes synthetic roses"));
            Save(first, Contact("Theo Okafor", "Eight years old"));
            before = await PromptAsync(first, bot, "What does Nana's garden need?");
        }

        await using var host = await SignedInAsync();
        Assert.Contains("Nana Ifeoma: Likes synthetic roses", Section(before, "Contacts named here"));
        Assert.DoesNotContain("Theo Okafor", before);
        Assert.DoesNotContain("Due in the next", before);

        var none = await PromptAsync(host, bot, "And the weather?");
        Assert.DoesNotContain("Contacts named here", none);
        Assert.Equal(Section(before, "Contacts named here"), Section(await PromptAsync(host, bot, "What does Nana's garden need?"), "Contacts named here"));
    }

    // Traces to: L2-009
    [Theory]
    [InlineData("Ask THEO okafor", "Theo Okafor,Ada Okafor")]
    [InlineData("Ada’s recital", "Ada Okafor")]
    [InlineData("Write to Émile", "Émile")]
    [InlineData("Is Jo there?", "Jo")]
    [InlineData("The theory of adaptation", "")]
    [InlineData("Go by train", "")]
    public void A_text_names_a_contact_by_whole_words(string text, string named)
    {
        var names = new[] { "Ada Okafor", "Theo Okafor", "Émile", "Jo", "By The Sea" }.ToDictionary(_ => Guid.NewGuid());

        var found = NamedContacts.In(text, names).Select(id => names[id]);

        Assert.Equal(named.Length == 0 ? [] : named.Split(','), found.Where(name => name != "By The Sea"));
    }

    private static string Section(string prompt, string heading) =>
        Regex.Match(prompt, $"(?s)## {heading}\n(.*?)(\n## |$)").Groups[1].Value;

    private async Task<string> PromptAsync(RunningHost host, Guid bot, string text)
    {
        var before = (await Tutti.JobsAsync()).GetArrayLength();
        await host.SendAsync(bot, text);
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() > before);
        return (await Tutti.JobsAsync())[before].GetProperty("draft").GetProperty("prompt").GetString()!.ReplaceLineEndings("\n");
    }

    private static Contact Contact(string name, string notes) => new(Guid.NewGuid(), name, notes, null, null, "This app", default);

    private static LifeEvent Birthday(string title, DateOnly date) => new(Guid.NewGuid(), date, title, "", true, [], null, null, "This app", default);

    private static void Save(RunningHost host, SharedRecord record) =>
        Assert.True(host.App.Services.GetRequiredService<IRecordStore>().TrySave(record, null, host.Clock.GetUtcNow()));
}
