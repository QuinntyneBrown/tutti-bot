using System.Text.RegularExpressions;
using TuttiBot.Testing;
using Xunit.Sdk;

namespace TuttiBot.Architecture.Tests;

public sealed partial class TraceTests
{
    // Traces to: L2-072
    [Fact]
    public void Each_test_names_the_requirement_it_traces_to()
    {
        var untraced = SourceFiles.All("tests")
            .Where(file => file.EndsWith("Tests.cs", StringComparison.Ordinal))
            .SelectMany(file => Untraced().Matches(File.ReadAllText(file)).Select(_ => Path.GetFileName(file)));
        var journeys = Directory.EnumerateFiles(Path.Combine(Repository.Root, "tests", "e2e", "journeys"), "*.spec.ts")
            .Where(file => !Ids(File.ReadLines(file).First()).Any())
            .Select(Path.GetFileName);

        Assert.Empty(untraced.Concat(journeys));
    }

    // Traces to: L2-072
    [Fact]
    public void Each_named_requirement_exists()
    {
        var known = Known();
        var files = SourceFiles.All("tests")
            .Concat(Directory.EnumerateFiles(Path.Combine(Repository.Root, "tests", "e2e", "journeys"), "*.ts"))
            .Concat(Directory.EnumerateFiles(Path.Combine(Repository.Root, "src", "whatsapp-sidecar", "test"), "*.mjs"));

        // Joined, so that this file does not name an unknown one itself.
        Assert.Equal(["L2-" + "999"], Unknown(known, "// Traces to: L2-001, L2-" + "999"));
        Assert.Empty(files.SelectMany(file => Unknown(known, File.ReadAllText(file)).Select(id => $"{Path.GetFileName(file)}: {id}")));
    }

    // Traces to: L2-072
    [Theory]
    [InlineData("    [Fact]\n    public void It_works()", 1)]
    [InlineData("    // It works.\n    [Theory]\n", 1)]
    [InlineData("    // Traces to: L2-001\n    [Fact]\n", 0)]
    [InlineData("    // Traces to: L2-001, L2-002\n    [Fact]\n", 0)]
    public void A_test_without_a_trace_is_reported(string source, int reported) =>
        Assert.Equal(reported, Untraced().Count(source));

    // Traces to: L2-072
    [Fact]
    public void Key_tests_and_failure_rows_are_selected_by_category()
    {
        var categories = new CategoryDiscoverer();

        Assert.Equal([new("Category", "KeyTest")], categories.GetTraits(Info<KeyTestAttribute>(nameof(Key))));
        Assert.Equal([new("Category", "FailureRow")], categories.GetTraits(Info<FailureRowAttribute>(nameof(Row))));
    }

    [KeyTest]
    private static void Key()
    {
    }

    [FailureRow("A synthetic row")]
    private static void Row()
    {
    }

    private static ReflectionAttributeInfo Info<T>(string method) => new(
        typeof(TraceTests).GetMethod(method, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            .CustomAttributes.Single(attribute => attribute.AttributeType == typeof(T)));

    private static HashSet<string> Known() =>
        [.. Heading().Matches(File.ReadAllText(Path.Combine(Repository.Root, "docs", "specs", "L2.md"))).Select(m => m.Groups[1].Value)];

    private static IEnumerable<string> Unknown(HashSet<string> known, string source) => source.Split('\n').SelectMany(Ids).Except(known);

    private static IEnumerable<string> Ids(string line) =>
        line.Contains("// Traces to: ") ? Id().Matches(line).Select(match => match.Value) : [];

    [GeneratedRegex(@"^## (L2-\d{3}):", RegexOptions.Multiline)]
    private static partial Regex Heading();

    [GeneratedRegex(@"L2-\d{3}")]
    private static partial Regex Id();

    // A test attribute with no "Traces to" comment directly above it.
    [GeneratedRegex(@"(?<!// Traces to: L2-\d{3}(?:, L2-\d{3})*\r?\n)^[ \t]*\[(?:Fact|Theory)\b", RegexOptions.Multiline)]
    private static partial Regex Untraced();
}
