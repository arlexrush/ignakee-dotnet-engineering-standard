using System.Text.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace INES.Conformance.Tests;

public sealed class CiEvidenceImporterTests
{
    private static CiImportContext Context(bool origin = true, bool independence = true) => new(
        "demo", "task-1", "abc123", "testing", "github-actions", "reviewer",
        "2026-12-26T20:00:00Z", origin, independence, "retention-1");

    private static JsonObject Import(string jobs, CiImportContext? context = null) =>
        GitHubActionsEvidenceImporter.Import(
            ContractStore.Parse(System.Text.Encoding.UTF8.GetBytes(jobs)),
            new Dictionary<string, string> { ["INES-QA-001-C001"] = "verify" },
            context ?? Context());

    private static JsonObject Evidence(JsonObject r) => r["evidence"]!.AsArray()[0]!.AsObject();
    private static JsonObject Finding(JsonObject r) => r["findings"]!.AsArray()[0]!.AsObject();

    [Fact]
    public void SuccessBecomesPassE2()
    {
        var r = Import("""{"jobs":[{"name":"verify","conclusion":"success","html_url":"https://example.invalid/jobs/1","completed_at":"2026-12-26T19:00:00Z","head_sha":"abc123"}]}""");
        Assert.Equal("PASS", Evidence(r)["result"]!.GetValue<string>());
        Assert.Equal("E2", Evidence(r)["level"]!.GetValue<string>());
        Assert.Equal("test_result", Evidence(r)["kind"]!.GetValue<string>());
        Assert.Equal("PASS", Finding(r)["result"]!.GetValue<string>());
    }

    [Fact]
    public void FailureBecomesFail()
    {
        var r = Import("""{"jobs":[{"name":"verify","conclusion":"failure","completed_at":"2026-12-26T19:00:00Z","head_sha":"abc123"}]}""");
        Assert.Equal("FAIL", Evidence(r)["result"]!.GetValue<string>());
        Assert.Equal("FAIL", Finding(r)["result"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("skipped")]
    [InlineData("cancelled")]
    public void SkippedOrCancelledIsNotRun(string conclusion)
    {
        var r = Import($$"""{"jobs":[{"name":"verify","conclusion":"{{conclusion}}","completed_at":"2026-12-26T19:00:00Z","head_sha":"abc123"}]}""");
        Assert.Equal("NOT_RUN", Evidence(r)["result"]!.GetValue<string>());
        Assert.Equal("NOT_RUN", Finding(r)["result"]!.GetValue<string>());
    }

    [Fact]
    public void AbsentJobIsNotRunWithoutEvidence()
    {
        var r = Import("""{"jobs":[]}""");
        Assert.Empty(r["evidence"]!.AsArray());
        Assert.Equal("NOT_RUN", Finding(r)["result"]!.GetValue<string>());
    }

    [Fact]
    public void WithoutIndependenceLevelIsE1()
    {
        var r = Import("""{"jobs":[{"name":"verify","conclusion":"success","completed_at":"2026-12-26T19:00:00Z","head_sha":"abc123"}]}""",
            Context(independence: false));
        Assert.Equal("E1", Evidence(r)["level"]!.GetValue<string>());
        Assert.False(Evidence(r)["independence_checked"]!.GetValue<bool>());
    }

    [Fact]
    public void HeadShaMismatchIsNeverPass()
    {
        var r = Import("""{"jobs":[{"name":"verify","conclusion":"success","completed_at":"2026-12-26T19:00:00Z","head_sha":"other999"}]}""");
        Assert.Equal("INCONCLUSIVE", Evidence(r)["result"]!.GetValue<string>());
        Assert.NotEqual("E2", Evidence(r)["level"]!.GetValue<string>());
    }
}
