using System.Text.Json;

namespace INES.Conformance;

/// <summary>Deterministic assessment of declarations at their stated assessment time.
/// It does not authenticate evidence, execute gates, or grant authorization.</summary>
public sealed class ConformanceEvaluator(ContractStore store)
{
    private static readonly string[] SubjectKeys = ["project_id", "subject_ref", "revision", "environment"];
    public const string Compliant = "COMPLIANT";
    public const string NonCompliant = "NON_COMPLIANT";
    public const string Partial = "PARTIALLY_COMPLIANT";
    public const string NotAssessed = "NOT_ASSESSED";
    public const string NotApplicable = "NOT_APPLICABLE";
    public const string ExceptionAccepted = "EXCEPTION_ACCEPTED";
    public const string Scope = "Structured declarations only; external evidence authenticity, gate execution and actual enforcement are not verified by this evaluator.";

    public ConformanceReport Evaluate(JsonElement assessment)
    {
        // Integrity checks bind the report to the exact package; not a signature/authentication check.
        var manifestBytes = File.ReadAllBytes(store.Asset("registry", "manifest.json"));
        var manifest = ContractStore.Parse(manifestBytes);
        var registryDigests = manifest.GetProperty("registry_digests");
        var schemaDigests = manifest.GetProperty("schema_digests");
        CheckDigests(registryDigests, "registry", ["controls.json", "profiles.json"]);
        CheckDigests(schemaDigests, "schemas",
            ["assessment.schema.json", "control-registry.schema.json", "conformance-report.schema.json"]);
        store.Validate("assessment", assessment);

        var registry = store.Load(store.Asset("registry", "controls.json"));
        store.Validate("control-registry", registry);
        var controls = registry.Items("controls").Unique("control_id");
        var profiles = store.Load(store.Asset("registry", "profiles.json"));
        var declared = assessment.Strings("profiles_declared").AsSet();
        var detected = assessment.Strings("profiles_detected").AsSet();
        var known = profiles.GetProperty("profiles").EnumerateObject().Select(x => x.Name).AsSet();
        var proposed = declared.Concat(detected).AsSet();
        if (!declared.Contains("baseline") || !proposed.IsSubsetOf(known))
            throw new ContractException("Unknown profile or missing baseline.");

        var effective = Closure(proposed);
        var coverage = assessment.Flag("profile_inventory_reviewed") &&
            Closure(detected).IsSubsetOf(Closure(declared));
        var findings = assessment.Items("findings").Unique("control_id");
        var evidence = assessment.Items("evidence").Unique("evidence_id");
        var exceptions = assessment.Items("exceptions").Unique("control_id");
        if (!findings.Keys.Concat(exceptions.Keys).Concat(evidence.Values.Select(x => x.Text("control_id")))
                .AsSet().IsSubsetOf(controls.Keys))
            throw new ContractException("Unknown control.");

        var now = assessment.Time("assessed_at");
        var reportItems = new List<ControlResult>(controls.Count);
        foreach (var (id, control) in controls)
        {
            var hasFinding = findings.TryGetValue(id, out var finding);
            var refs = hasFinding ? finding.Strings("evidence_refs") : [];
            if (!effective.Overlaps(control.Strings("profiles_any")))
            {
                reportItems.Add(new(id, NotApplicable, ["No active profile"], refs));
                continue;
            }

            var minLevel = assessment.Text("risk_tier") is "T2" or "T3" ||
                control.Text("severity") == "CRITICAL" ? 2 : 1;
            var applicable = evidence.Values.Where(e => Good(e, id, minLevel) &&
                e.Text("kind") != "approval_record").ToArray();
            var valid = refs.Where(evidence.ContainsKey).Select(r => evidence[r])
                .Where(e => Good(e, id, minLevel) && e.Text("kind") != "approval_record").ToArray();
            var failureRefs = applicable.Where(e => e.Text("result") == "FAIL")
                .Select(e => e.Text("evidence_id")).ToArray();
            string status;
            string reason;
            if (failureRefs.Length > 0)
            {
                var accepted = exceptions.TryGetValue(id, out var exception) &&
                    ExceptionValid(exception, id, control, minLevel);
                status = accepted ? ExceptionAccepted : NonCompliant;
                reason = "Confirmed failure in inspected evidence";
                var completeRefs = refs.Concat(failureRefs);
                if (accepted)
                    completeRefs = completeRefs.Append(exception.Text("approval_evidence_ref"));
                refs = completeRefs.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
            }
            else if (!hasFinding || !coverage)
                (status, reason) = (NotAssessed, "Finding absent or profile inventory unresolved");
            else if (finding.Text("result") is "NOT_RUN" or "INCONCLUSIVE" or "FAIL")
                (status, reason) = (NotAssessed, "No sufficient evidence of a complete result");
            else if (refs.Length == 0 || valid.Length != refs.Length)
                (status, reason) = (NotAssessed, "Missing, unrelated or insufficient evidence");
            else if (applicable.Any(e => e.Text("result") != "PASS"))
                (status, reason) = (NotAssessed, "Conflicting or incomplete evidence");
            else if (!control.Strings("evidence_required").AsSet().IsSubsetOf(valid.Select(e => e.Text("kind"))))
                (status, reason) = (NotAssessed, "Required evidence kinds absent");
            else if (finding.Text("scope_covered") == "FULL" &&
                     finding.Items("limitations").Length == 0 &&
                     valid.All(e => e.Items("limitations").Length == 0))
                (status, reason) = (Compliant, "Complete declaration with inspected evidence references");
            else if (finding.Text("scope_covered") == "PARTIAL")
                (status, reason) = (Partial, "Only partial scope covered");
            else
                (status, reason) = (NotAssessed, "Unresolved limitations or unknown scope");
            reportItems.Add(new(id, status, [reason], refs));
        }

        var relevant = reportItems.Where(r => controls[r.ControlId].Text("obligation") == "MUST" &&
            r.Status != NotApplicable).Select(r => r.Status).ToArray();
        var eligible = coverage && relevant.Length > 0 &&
            relevant.All(s => s is Compliant or ExceptionAccepted);
        var overall = relevant.Contains(NonCompliant) ? NonCompliant :
            coverage && relevant.Length > 0 && relevant.All(s => s == Compliant) ? Compliant :
            relevant.Any(s => s is Compliant or Partial or ExceptionAccepted) ? Partial : NotAssessed;
        var report = new ConformanceReport(
            assessment.Text("edition"), assessment.Text("project_id"), assessment.Text("subject_ref"),
            assessment.Text("revision"), assessment.Text("environment"), assessment.Text("assessor_ref"),
            assessment.Text("assessed_at"), registryDigests.Text("controls.json"),
            ContractStore.Sha256(manifestBytes), effective.Order(StringComparer.Ordinal).ToArray(),
            overall, eligible, Scope, reportItems.ToArray());
        store.Validate("conformance-report", JsonSerializer.SerializeToElement(report));
        return report;

        HashSet<string> Closure(IEnumerable<string> seed)
        {
            var closure = seed.AsSet();
            closure.Add("baseline");
            var implications = profiles.GetProperty("implications");
            bool changed;
            do
            {
                changed = false;
                foreach (var profile in closure.ToArray())
                    if (implications.TryGetProperty(profile, out var next))
                        foreach (var target in next.EnumerateArray())
                        {
                            var name = target.GetString() ?? throw new ContractException("Invalid profile implication.");
                            if (!known.Contains(name)) throw new ContractException("Unknown implied profile.");
                            changed |= closure.Add(name);
                        }
            } while (changed);
            return closure;
        }

        bool Matches(JsonElement record, string id) => record.Text("control_id") == id &&
            SubjectKeys.All(k => record.Text(k) == assessment.Text(k));

        bool Good(JsonElement record, string id, int minimum)
        {
            var level = record.Text("level");
            var number = level[1] - '0'; // E0–E3 constrained by schema.
            return Matches(record, id) && record.Flag("origin_checked") &&
                record.Text("inspector_ref") == assessment.Text("assessor_ref") &&
                record.Time("recorded_at") <= record.Time("inspected_at") &&
                record.Time("inspected_at") <= now && number >= minimum &&
                (number < 2 || (record.Flag("independence_checked") &&
                    record.Text("actor_ref") != record.Text("inspector_ref") &&
                    assessment.Text("assessor_ref") != assessment.Text("actor_ref"))) &&
                (level != "E3" || (record.Flag("integrity_checked") &&
                    record.TryGetProperty("content_digest", out var digest) &&
                    digest.ValueKind == JsonValueKind.String && !string.IsNullOrEmpty(digest.GetString())));
        }

        bool ExceptionValid(JsonElement exception, string id, JsonElement control, int minimum)
        {
            if (!control.Flag("exception_allowed") || control.Text("severity") == "CRITICAL")
                return false;
            return Matches(exception, id) && !exception.Flag("revoked") &&
                exception.Flag("approver_authority_checked") &&
                exception.Text("requester_ref") == assessment.Text("actor_ref") &&
                exception.Text("approver_ref") != exception.Text("requester_ref") &&
                exception.Time("approved_at") <= now && now < exception.Time("expires_at") &&
                evidence.TryGetValue(exception.Text("approval_evidence_ref"), out var approval) &&
                Good(approval, id, Math.Max(2, minimum)) &&
                approval.Text("kind") == "approval_record" &&
                approval.Text("actor_ref") == exception.Text("approver_ref") &&
                exception.Time("approved_at") <= approval.Time("recorded_at") &&
                approval.Text("result") == "PASS";
        }
    }

    private void CheckDigests(JsonElement digests, string folder, string[] mandatory)
    {
        if (mandatory.Any(name => !digests.TryGetProperty(name, out _)))
            throw new ContractException("Required checksum absent.");
        foreach (var entry in digests.EnumerateObject())
            if (!string.Equals(ContractStore.Sha256File(store.Asset(folder, entry.Name)),
                entry.Value.GetString(), StringComparison.Ordinal))
                throw new ContractException("Package checksum mismatch.");
    }
}
