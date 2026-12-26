using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text;
using Json.Schema;
using Xunit;

namespace INES.Conformance.Tests;

public sealed class ConformanceTests
{
    private static readonly string Root = FindRoot();
    private static readonly ContractStore Store = new(Root);
    private static readonly ConformanceEvaluator Evaluator = new(Store);
    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "registry", "manifest.json")))
                return dir.FullName;
        throw new DirectoryNotFoundException("INES package root not found.");
    }
    private static string PathTo(string relative) => Path.Combine(Root, relative);
    private static JsonObject Read(string path) => JsonNode.Parse(File.ReadAllText(PathTo(path)))!.AsObject();
    private static JsonObject Full() => Read("examples/assessment-compliant-synthetic.json");
    private static JsonObject Pending() => Read("examples/assessment-pending.json");
    private static JsonArray Arr(JsonObject a, string key) => a[key]!.AsArray();
    private static JsonObject Item(JsonObject a, string key, int index = 0) => Arr(a, key)[index]!.AsObject();
    private static string Str(JsonObject a, string key) => a[key]!.GetValue<string>();
    private static ConformanceReport Evaluate(JsonObject a) => Evaluator.Evaluate(JsonSerializer.SerializeToElement(a));
    private static ControlResult Control(ConformanceReport r, string id) => Assert.Single(r.Controls, x => x.ControlId == id);
    private static void Fail(JsonObject a, string id)
    {
        Arr(a, "findings").Single(f => (string?)f!["control_id"] == id)!["result"] = "FAIL";
        foreach (var e in Arr(a, "evidence").Where(e => (string?)e!["control_id"] == id))
            e!["result"] = "FAIL";
    }
    private const string Critical = "INES-SEC-001-C801";
    private const string Governance = "INES-GOV-001-C801";
    private static void AddException(JsonObject a, string id)
    {
        var e = Arr(a, "evidence").First(e => (string?)e!["control_id"] == id)!.DeepClone().AsObject();
        e["evidence_id"] = "approval-" + id;
        e["kind"] = "approval_record";
        e["result"] = "PASS";
        e["actor_ref"] = "demo-approver";
        e["recorded_at"] = "2026-12-21T10:00:00Z";
        Arr(a, "evidence").Add(e);
        Arr(a, "exceptions").Add(new JsonObject
        {
            ["exception_id"] = "exception-" + id, ["control_id"] = id,
            ["project_id"] = Str(a,"project_id"), ["subject_ref"] = Str(a,"subject_ref"),
            ["revision"] = Str(a,"revision"), ["environment"] = Str(a,"environment"),
            ["requester_ref"] = Str(a,"actor_ref"), ["approver_ref"] = "demo-approver",
            ["approved_at"] = "2026-12-21T09:00:00Z", ["expires_at"] = "2026-12-22T09:00:00Z",
            ["revoked"] = false, ["reason"] = "Synthetic", ["mitigation"] = "Synthetic",
            ["residual_risk"] = "Synthetic", ["approval_evidence_ref"] = Str(e,"evidence_id"),
            ["approver_authority_checked"] = true
        });
    }

    [Fact]
    public void SchemasConformToDraft202012()
    {
        var files = Directory.GetFiles(PathTo("schemas"), "*.json");
        Assert.Equal(15, files.Length);
        foreach (var file in files)
        {
            var node = JsonNode.Parse(File.ReadAllText(file));
            var result = MetaSchemas.Draft202012.Evaluate(node, new EvaluationOptions { OutputFormat = OutputFormat.List });
            Assert.True(result.IsValid, file);
            _ = JsonSchema.FromText(File.ReadAllText(file));
        }
    }

    [Fact]
    public void RegistryAndSourcesAreConsistent()
    {
        var m = Store.Load(PathTo("registry/manifest.json"));
        var r = Store.Load(PathTo("registry/controls.json"));
        Store.Validate("control-registry", r);
        var controls = r.GetProperty("controls").EnumerateArray().ToArray();
        var documents = m.GetProperty("documents").EnumerateArray().ToArray();
        Assert.Equal(208, controls.Length);
        Assert.Equal(63, documents.Length);
        Assert.Equal(controls.Length, controls.Select(c => c.GetProperty("control_id").GetString()).Distinct().Count());
        Assert.Equal(documents.Length, documents.Select(d => d.GetProperty("policy_id").GetString()).Distinct().Count());
        foreach (var d in documents)
        {
            Assert.Equal(d.GetProperty("digest").GetString(), ContractStore.Sha256File(PathTo(d.GetProperty("path").GetString()!)));
            if (d.GetProperty("role").GetString() == "normative_proposal")
                Assert.Contains(controls, c => c.GetProperty("policy_id").GetString() == d.GetProperty("policy_id").GetString() &&
                    c.GetProperty("control_id").GetString()!.EndsWith("C900", StringComparison.Ordinal));
        }
        foreach (var c in controls)
            Assert.Contains(c.GetProperty("control_id").GetString()!, File.ReadAllText(PathTo(c.GetProperty("source_path").GetString()!)));
        foreach (var folder in new[] { "registry", "schema" })
            foreach (var property in m.GetProperty(folder + "_digests").EnumerateObject())
                Assert.Equal(property.Value.GetString(), ContractStore.Sha256File(PathTo((folder == "schema" ? "schemas" : folder) + "/" + property.Name)));
        Assert.Equal(m.GetProperty("source_sha256").GetString(), ContractStore.Sha256File(PathTo("history/INES_HANDBOOK_COMPLETO_v0.6.0.md")));
    }

    [Fact] public void PendingStatus() => Assert.Equal("NOT_ASSESSED", Evaluate(Pending()).Status);
    [Fact] public void FullStatus() { var r = Evaluate(Full()); Assert.Equal("COMPLIANT",r.Status); Assert.True(r.DocumentaryEligible); }
    [Fact] public void OmittedFinding() { var a=Full(); var f=Arr(a,"findings").Single(x=>(string?)x!["control_id"]==Governance); Arr(a,"findings").Remove(f); Assert.Equal("PARTIALLY_COMPLIANT",Evaluate(a).Status); }
    [Fact] public void MissingEvidence() { var a=Full(); var id=Str(Item(a,"evidence"),"control_id"); Arr(a,"evidence").RemoveAt(0); Assert.Equal("NOT_ASSESSED",Control(Evaluate(a),id).Status); }
    [Fact] public void WrongEnvironment() { var a=Full(); var e=Item(a,"evidence"); e["environment"]="production"; Assert.Equal("NOT_ASSESSED",Control(Evaluate(a),Str(e,"control_id")).Status); }
    [Fact] public void MissingInventory() { var a=Full(); a["profile_inventory_reviewed"]=false; Assert.Equal("NOT_ASSESSED",Evaluate(a).Status); }
    [Fact] public void InvalidBaseline() { var a=Full(); a["profiles_declared"]=new JsonArray("agent"); Assert.Throws<ContractException>(()=>Evaluate(a)); }
    [Fact] public void NotRun() { var a=Full(); var f=Item(a,"findings"); f["result"]="NOT_RUN"; Assert.Equal("NOT_ASSESSED",Control(Evaluate(a),Str(f,"control_id")).Status); }
    [Fact] public void WrongRevision() { var a=Full(); var e=Item(a,"evidence"); e["revision"]="old"; Assert.Equal("NOT_ASSESSED",Control(Evaluate(a),Str(e,"control_id")).Status); }
    [Fact] public void CriticalFailure() { var a=Full(); Fail(a,Critical); Assert.Equal("NON_COMPLIANT",Evaluate(a).Status); }
    [Fact] public void CriticalException() { var a=Full(); Fail(a,Critical); AddException(a,Critical); Assert.False(Evaluate(a).DocumentaryEligible); }
    [Fact] public void ValidException() { var a=Full(); Fail(a,Governance); AddException(a,Governance); var r=Evaluate(a); Assert.Equal("PARTIALLY_COMPLIANT",r.Status); Assert.True(r.DocumentaryEligible); }
    [Fact] public void ExpiredException() { var a=Full(); Fail(a,Governance); AddException(a,Governance); Item(a,"exceptions")["expires_at"]="2026-12-21T11:00:00Z"; Assert.Equal("NON_COMPLIANT",Evaluate(a).Status); }
    [Fact] public void RevokedException() { var a=Full(); Fail(a,Governance); AddException(a,Governance); Item(a,"exceptions")["revoked"]=true; Assert.Equal("NON_COMPLIANT",Evaluate(a).Status); }
    [Fact] public void SelfApproval() { var a=Full(); Fail(a,Governance); AddException(a,Governance); Item(a,"exceptions")["approver_ref"]=Str(a,"actor_ref"); Assert.Equal("NON_COMPLIANT",Evaluate(a).Status); }
    [Fact] public void CriticalEvidenceE1() { var a=Full(); foreach(var e in Arr(a,"evidence").Where(e=>(string?)e!["control_id"]==Critical)) e!["level"]="E1"; Assert.Equal("NOT_ASSESSED",Control(Evaluate(a),Critical).Status); }
    [Fact] public void UndisclosedProfile() { var a=Full(); Arr(a,"profiles_detected").Add("web-api"); Assert.False(Evaluate(a).DocumentaryEligible); }
    [Fact] public void UnknownProfile() { var a=Full(); Arr(a,"profiles_declared").Add("bogus"); Assert.Throws<ContractException>(()=>Evaluate(a)); }
    [Fact] public void DuplicateFinding() { var a=Full(); var f=Item(a,"findings").DeepClone(); f["result"]="NOT_RUN"; Arr(a,"findings").Add(f); Assert.Throws<ContractException>(()=>Evaluate(a)); }
    [Fact] public void UnknownControl() { var a=Full(); Item(a,"findings")["control_id"]="bogus"; Assert.Throws<ContractException>(()=>Evaluate(a)); }
    [Fact] public void PartialScope() { var a=Full(); Item(a,"findings")["scope_covered"]="PARTIAL"; Assert.Equal("PARTIALLY_COMPLIANT",Evaluate(a).Status); }
    [Fact] public void Independence() { var a=Full(); a["actor_ref"]=Str(a,"assessor_ref"); Assert.NotEqual("COMPLIANT",Evaluate(a).Status); }
    [Fact] public void WrongEdition() { var a=Full(); a["edition"]="0.6.0"; Assert.Throws<ContractException>(()=>Evaluate(a)); }
    [Fact] public void ConflictingEvidence() { var a=Full(); var e=Item(a,"evidence").DeepClone(); e["evidence_id"]="contradicting"; e["result"]="FAIL"; Arr(a,"evidence").Add(e); Assert.Equal("NON_COMPLIANT",Evaluate(a).Status); }
    [Fact] public void EvidenceLimitations() { var a=Full(); var e=Item(a,"evidence"); e["limitations"]=new JsonArray("Scope unclear"); Assert.Equal("NOT_ASSESSED",Control(Evaluate(a),Str(e,"control_id")).Status); }

    [Fact]
    public void RejectsFalseAuthorization()
    {
        var input = ContractStore.Parse(Encoding.UTF8.GetBytes("""
        {"edition":"0.7.0-review","project_id":"x","subject_ref":"s","revision":"r","environment":"testing","task_id":"t","decision_id":"d","action_id":"a","actor_ref":"actor","action":"write","resource_ref":"res","tenant_ref":null,"risk_tier":"T2","policy_classification":"HUMAN_APPROVAL","technical_permission":"DENY","conditions_met":true,"approval_ref":null,"approval_verified":false,"decision":"ALLOW","decided_at":"2026-12-21T12:00:00Z","expires_at":null,"reason":"example","evidence_refs":[]}
        """));
        Assert.Throws<ContractException>(()=>Store.Validate("authorization-decision", input));
    }

    [Fact]
    public void RejectsFalseHandoff()
    {
        var input = ContractStore.Parse(Encoding.UTF8.GetBytes("""
        {"edition":"0.7.0-review","project_id":"x","subject_ref":"s","revision":"r","environment":"testing","task_id":"t","work_state":"IMPLEMENTED","verification_state":"NOT_RUN","delivery_state":"COMPLETED","acceptance_complete":true,"mandatory_checks_complete":false,"artifacts":[],"criteria_status":[{"criterion_id":"a","result":"PASS","evidence_refs":["r"]}],"risk_refs":[],"incident_refs":[],"next_safe_step":"review"}
        """));
        Assert.Throws<ContractException>(()=>Store.Validate("delivery-handoff", input));
    }

    [Fact] public void DuplicateJsonProperty() => Assert.Throws<ContractException>(() => ContractStore.Parse("""{"edition":"one","edition":"two"}"""u8));
    [Fact] public void RejectsInvalidDate() { var a=Full(); a["assessed_at"]="2026-02-31T12:00:00Z"; Assert.Throws<ContractException>(()=>Evaluate(a)); }
    [Fact] public void RejectsMissingTimezone() { var a=Full(); a["assessed_at"]="2026-12-21T12:00:00"; Assert.Throws<ContractException>(()=>Evaluate(a)); }
    [Fact] public void EvidenceFromFuture() { var a=Full(); var e=Item(a,"evidence"); e["inspected_at"]="2026-12-22T12:00:00Z"; Assert.Equal("NOT_ASSESSED",Control(Evaluate(a),Str(e,"control_id")).Status); }
    [Fact] public void DuplicateEvidenceId() { var a=Full(); Arr(a,"evidence").Add(Item(a,"evidence").DeepClone()); Assert.Throws<ContractException>(()=>Evaluate(a)); }
    [Fact] public void ScopeOfReportIsExplicit() => Assert.Equal(ConformanceEvaluator.Scope, Evaluate(Full()).ScopeNote);

    [Theory]
    [InlineData("pending",1)]
    [InlineData("compliant-synthetic",0)]
    [InlineData("noncompliant-synthetic",1)]
    public void ExamplesMatchExpectedReports(string name, int exitCode)
    {
        using var output=new StringWriter();
        using var error=new StringWriter();
        Assert.Equal(exitCode, global::Command.Run(["--root",Root,PathTo("examples/assessment-"+name+".json")],output,error));
        Assert.Equal("", error.ToString());
        var expected=Read("examples/report-"+name+".json");
        Assert.True(JsonNode.DeepEquals(expected, JsonNode.Parse(output.ToString())), "Report differs: "+name);
    }

    [Theory]
    [InlineData("new-project", "NOT_ASSESSED", "INES-CORE-001-C900", "NOT_ASSESSED")]
    [InlineData("in-progress", "PARTIALLY_COMPLIANT", Governance, "COMPLIANT")]
    [InlineData("delivered", "NON_COMPLIANT", Critical, "NON_COMPLIANT")]
    public void AdoptionScenarios(string scenario, string expected, string controlId, string controlStatus)
    {
        var path = PathTo("examples/adoption/assessment-" + scenario + ".json");
        var report = Evaluator.Evaluate(Store.Load(path));
        Assert.Equal(expected, report.Status);
        Assert.False(report.DocumentaryEligible);
        Assert.Equal(controlStatus, Control(report, controlId).Status);
        using var output = new StringWriter();
        using var error = new StringWriter();
        Assert.Equal(1, global::Command.Run(["--root", Root, path], output, error));
        Assert.Equal("", error.ToString());
        Assert.Equal(expected, JsonNode.Parse(output.ToString())!["status"]!.GetValue<string>());
    }

    [Fact] public void CliRejectsInvalidInvocation()
    {
        using var output=new StringWriter();
        using var error=new StringWriter();
        Assert.Equal(2,global::Command.Run([],output,error));
        Assert.Equal("",output.ToString());
        Assert.NotEmpty(error.ToString());
    }

    [Theory]
    [InlineData("registry","controls.json")]
    [InlineData("schemas","assessment.schema.json")]
    public void RejectsChangedPackageAsset(string folder,string name)
    {
        var temp=Path.Combine(Path.GetTempPath(),"ines-"+Guid.NewGuid().ToString("N"));
        try
        {
            foreach(var dir in new[]{"registry","schemas"})
            {
                Directory.CreateDirectory(Path.Combine(temp,dir));
                foreach(var file in Directory.GetFiles(PathTo(dir),"*.json"))
                    File.Copy(file,Path.Combine(temp,dir,Path.GetFileName(file)));
            }
            File.AppendAllText(Path.Combine(temp,folder,name)," ");
            Assert.Throws<ContractException>(()=>new ConformanceEvaluator(new ContractStore(temp)).Evaluate(JsonSerializer.SerializeToElement(Pending())));
        }
        finally { if (Directory.Exists(temp)) Directory.Delete(temp,true); }
    }
}
