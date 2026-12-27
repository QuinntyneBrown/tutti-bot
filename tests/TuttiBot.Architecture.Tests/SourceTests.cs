using System.Text.RegularExpressions;

namespace TuttiBot.Architecture.Tests;

public sealed partial class SourceTests
{
    // Traces to: L2-073
    [Fact]
    public void Each_file_declares_one_type()
    {
        var crowded = SourceFiles.All("src", "tests")
            .Where(file => Declaration().Count(File.ReadAllText(file)) > 1)
            .Select(Path.GetFileName);

        Assert.Empty(crowded);
    }

    // Traces to: L2-072
    [Fact]
    public void Each_test_names_the_requirement_it_traces_to()
    {
        var untraced = SourceFiles.All("tests")
            .Where(file => file.EndsWith("Tests.cs", StringComparison.Ordinal))
            .SelectMany(file => Untraced().Matches(File.ReadAllText(file)).Select(_ => Path.GetFileName(file)));

        Assert.Empty(untraced);
    }

    // A type declared at the start of a line or one level in; nested types sit deeper.
    [GeneratedRegex(@"^(?:(?:public|internal|sealed|static|abstract|partial|readonly) )*(?:class|record|struct|interface|enum) \w", RegexOptions.Multiline)]
    private static partial Regex Declaration();

    // A test attribute whose block of attributes has no "Traces to" comment above it.
    [GeneratedRegex(@"(?<!// Traces to: L2-\d{3}\r?\n)^[ \t]*\[(?:Fact|Theory)\]", RegexOptions.Multiline)]
    private static partial Regex Untraced();
}
