using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Tests;

public sealed class ControlledActionsTests
{
    // Traces to: L2-039
    [Fact]
    public void Photo_staging_copies_inputs_reports_new_files_and_detects_changed_originals()
    {
        var root = Path.Combine(Path.GetTempPath(), "tutti-photo-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var originals = Path.Combine(root, "originals");
            var staging = Path.Combine(root, "staging");
            Directory.CreateDirectory(originals);
            var original = Path.Combine(originals, "cat.png");
            File.WriteAllText(original, "original-bytes");

            var staged = PhotoStagingService.Stage([original], staging);
            Assert.Single(staged.StagedFiles);
            Assert.Equal("original-bytes", File.ReadAllText(staged.StagedFiles[0]));

            var output = Path.Combine(staging, "cat-edited.png");
            File.WriteAllText(output, "edited-bytes");
            var clean = PhotoStagingService.Verify(staged);
            Assert.Empty(clean.ChangedOriginals);
            Assert.Contains(output, clean.NewFiles);

            File.WriteAllText(original, "tampered-bytes");
            var tampered = PhotoStagingService.Verify(staged);
            Assert.Equal([Path.GetFullPath(original)], tampered.ChangedOriginals);
        }
        finally
        {
            if (Directory.Exists(root))
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }

    // Traces to: L2-051
    [Theory]
    [InlineData(RequestPurpose.Think, JobFactory.ThinkingCapability)]
    [InlineData(RequestPurpose.Extract, JobFactory.ThinkingCapability)]
    [InlineData(RequestPurpose.Compare, JobFactory.ThinkingCapability)]
    [InlineData(RequestPurpose.Minutes, JobFactory.ThinkingCapability)]
    [InlineData(RequestPurpose.Research, JobFactory.ResearchCapability)]
    public void Every_restricted_job_carries_its_agent_capability(RequestPurpose purpose, string expectedCapability)
    {
        var factory = new JobFactory();
        var request = factory.Draft(new JobSpec(Guid.NewGuid(), purpose, "Safe synthetic prompt"));
        using var doc = JsonDocument.Parse(request.Body);
        var caps = doc.RootElement.GetProperty("requiredCapabilities").EnumerateArray().Select(e => e.GetString()).ToList();
        Assert.Contains(expectedCapability, caps);
    }

    // Traces to: L2-028
    [Theory]
    [InlineData(RequestPurpose.Think)]
    [InlineData(RequestPurpose.Photo)]
    [InlineData(RequestPurpose.General)]
    public void Personal_and_general_jobs_default_to_local_only(RequestPurpose purpose)
    {
        var factory = new JobFactory();
        var request = factory.Draft(new JobSpec(Guid.NewGuid(), purpose, "Private personal task"));
        using var doc = JsonDocument.Parse(request.Body);
        Assert.True(doc.RootElement.GetProperty("localOnly").GetBoolean());
    }

    // Traces to: L2-052
    [Fact]
    public void Untrusted_general_job_always_asks_for_approval()
    {
        var action = new BotAction(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, 0, "jobs.run",
            """{"prompt":"run report"}""", "reason", ActionState.Proposed, Tainted: true);
        Assert.True(TaintRule.Asks(action));
    }
}
