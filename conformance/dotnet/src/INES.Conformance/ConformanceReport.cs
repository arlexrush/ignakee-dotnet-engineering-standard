using System.Text.Json.Serialization;

namespace INES.Conformance;

public sealed record ControlResult(
    [property: JsonPropertyName("control_id")] string ControlId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("reasons")] string[] Reasons,
    [property: JsonPropertyName("evidence_refs")] string[] EvidenceRefs);

public sealed record ConformanceReport(
    [property: JsonPropertyName("edition")] string Edition,
    [property: JsonPropertyName("project_id")] string ProjectId,
    [property: JsonPropertyName("subject_ref")] string SubjectRef,
    [property: JsonPropertyName("revision")] string Revision,
    [property: JsonPropertyName("environment")] string Environment,
    [property: JsonPropertyName("assessor_ref")] string AssessorRef,
    [property: JsonPropertyName("assessed_at")] string AssessedAt,
    [property: JsonPropertyName("catalog_digest")] string CatalogDigest,
    [property: JsonPropertyName("manifest_digest")] string ManifestDigest,
    [property: JsonPropertyName("profiles_effective")] string[] ProfilesEffective,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("documentary_eligible")] bool DocumentaryEligible,
    [property: JsonPropertyName("scope_note")] string ScopeNote,
    [property: JsonPropertyName("controls")] ControlResult[] Controls);
