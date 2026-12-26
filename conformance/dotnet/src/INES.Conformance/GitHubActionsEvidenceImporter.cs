using System.Text.Json;
using System.Text.Json.Nodes;

namespace INES.Conformance;

/// <summary>Context declared by the assessor when importing CI evidence. Origin and
/// independence are declarations the assessor must have actually verified; the
/// importer never upgrades them on its own.</summary>
public sealed record CiImportContext(
    string ProjectId, string SubjectRef, string Revision, string Environment,
    string ActorRef, string InspectorRef, string InspectedAt,
    bool OriginChecked, bool IndependenceChecked, string RetentionPolicyRef);

/// <summary>Imports real GitHub Actions job results as INES evidence records.
/// A job conclusion is never invented: success is PASS, failure is FAIL, and
/// skipped/cancelled/absent jobs are NOT_RUN. Evidence reaches E2 only when the
/// assessor declares verified origin and independence with distinct actors.</summary>
public static class GitHubActionsEvidenceImporter
{
    public static JsonObject Import(JsonElement jobsPayload,
        IReadOnlyDictionary<string, string> controlToJob, CiImportContext context)
    {
        var jobs = Jobs(jobsPayload);
        var evidence = new JsonArray();
        var findings = new JsonArray();
        foreach (var (controlId, jobName) in controlToJob.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var job = jobs.FirstOrDefault(j =>
                j.TryGetProperty("name", out var n) && n.GetString() == jobName);
            if (job.ValueKind == JsonValueKind.Undefined)
            {
                findings.Add(Finding(controlId, "NOT_RUN", "UNKNOWN", [],
                    [$"Job '{jobName}' absent from CI payload; not executed or not reported."]));
                continue;
            }
            var limitations = new List<string>();
            var conclusion = job.TryGetProperty("conclusion", out var c) &&
                             c.ValueKind == JsonValueKind.String ? c.GetString() : null;
            var result = conclusion switch
            {
                "success" => "PASS",
                "failure" or "timed_out" or "action_required" => "FAIL",
                "skipped" or "cancelled" or "neutral" or "stale" or null => "NOT_RUN",
                _ => "INCONCLUSIVE"
            };
            var headSha = job.TryGetProperty("head_sha", out var sha) &&
                          sha.ValueKind == JsonValueKind.String ? sha.GetString() : null;
            if (headSha is not null && headSha != context.Revision)
            {
                result = "INCONCLUSIVE";
                limitations.Add("Job head_sha does not match the assessed revision.");
            }
            var completedAt = job.TryGetProperty("completed_at", out var done) &&
                              done.ValueKind == JsonValueKind.String ? done.GetString() : null;
            if (completedAt is null)
            {
                completedAt = context.InspectedAt;
                limitations.Add("Job has no completed_at; recorded_at falls back to inspection time.");
            }
            var htmlUrl = job.TryGetProperty("html_url", out var url) &&
                          url.ValueKind == JsonValueKind.String ? url.GetString() : null;
            var independent = context.IndependenceChecked &&
                              context.ActorRef != context.InspectorRef;
            var level = context.OriginChecked && independent && limitations.Count == 0 ? "E2" :
                        context.OriginChecked ? "E1" : "E0";
            var evidenceId = controlId + "-ci-" + Slug(jobName);
            evidence.Add(new JsonObject
            {
                ["evidence_id"] = evidenceId,
                ["control_id"] = controlId,
                ["project_id"] = context.ProjectId,
                ["subject_ref"] = context.SubjectRef,
                ["revision"] = context.Revision,
                ["environment"] = context.Environment,
                ["kind"] = "test_result",
                ["origin_ref"] = htmlUrl ?? ("github-actions/job/" + jobName),
                ["source_system"] = "github-actions",
                ["recorded_at"] = completedAt,
                ["inspected_at"] = context.InspectedAt,
                ["actor_ref"] = context.ActorRef,
                ["inspector_ref"] = context.InspectorRef,
                ["level"] = level,
                ["origin_checked"] = context.OriginChecked,
                ["independence_checked"] = independent,
                ["integrity_checked"] = false,
                ["result"] = result,
                ["classification"] = "internal",
                ["retention_policy_ref"] = context.RetentionPolicyRef,
                ["limitations"] = ToArray(limitations),
                ["content_digest"] = null
            });
            findings.Add(Finding(controlId, result,
                result is "PASS" or "FAIL" ? "FULL" : "UNKNOWN",
                [evidenceId], limitations));
        }
        return new JsonObject { ["evidence"] = evidence, ["findings"] = findings };
    }

    private static JsonElement[] Jobs(JsonElement payload)
    {
        if (payload.ValueKind == JsonValueKind.Array)
            return payload.EnumerateArray().ToArray();
        if (payload.ValueKind == JsonValueKind.Object &&
            payload.TryGetProperty("jobs", out var jobs) &&
            jobs.ValueKind == JsonValueKind.Array)
            return jobs.EnumerateArray().ToArray();
        throw new ContractException("CI payload must be a job array or an object with a jobs array.");
    }

    private static JsonObject Finding(string controlId, string result, string scope,
        string[] refs, List<string> limitations) => new()
    {
        ["control_id"] = controlId,
        ["result"] = result,
        ["scope_covered"] = scope,
        ["evidence_refs"] = ToArray(refs),
        ["limitations"] = ToArray(limitations)
    };

    private static JsonArray ToArray(IEnumerable<string> values)
    {
        var array = new JsonArray();
        foreach (var value in values) array.Add(value);
        return array;
    }

    private static string Slug(string name) => new(name.ToLowerInvariant()
        .Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
}
