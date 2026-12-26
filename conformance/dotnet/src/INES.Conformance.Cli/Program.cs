using System.Text.Json;
using INES.Conformance;

return Command.Run(args, Console.Out, Console.Error);

public static class Command
{
    /// <summary>Exit code 0: compliant or import written, 1: non-compliant or
    /// incomplete, 2: invalid input.</summary>
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        try
        {
            if (args.Length == 4 && args[0] == "import-ci")
                return ImportCi(args[1], args[2], args[3], output);
            if (args.Length != 3 || args[0] != "--root" || args[1].Length == 0 || args[2].Length == 0)
            {
                error.WriteLine("Usage: INES.Conformance.Cli --root <INES package root> <assessment.json>");
                error.WriteLine("   or: INES.Conformance.Cli import-ci <jobs.json> <mapping.json> <context.json>");
                return 2;
            }
            var store = new ContractStore(args[1]);
            var report = new ConformanceEvaluator(store).Evaluate(store.Load(args[2]));
            output.WriteLine(JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
            return report.Status == ConformanceEvaluator.Compliant ? 0 : 1;
        }
        catch (Exception ex) when (ex is ContractException or JsonException or IOException or
                                   UnauthorizedAccessException or ArgumentException or
                                   InvalidOperationException or KeyNotFoundException or FormatException)
        {
            // Do not echo input or validator internals that could disclose evidence data.
            error.WriteLine("Invalid assessment, CI payload or INES package.");
            return 2;
        }
    }

    // jobs.json: GitHub Actions list-jobs payload ({"jobs":[...]} or a bare array).
    // mapping.json: {"<control_id>": "<job name>", ...}
    // context.json: CiImportContext fields in snake_case; origin_checked and
    // independence_checked are assessor declarations, never assumed.
    private static int ImportCi(string jobsPath, string mappingPath, string contextPath,
        TextWriter output)
    {
        var jobs = ContractStore.Parse(File.ReadAllBytes(jobsPath));
        var mapping = ContractStore.Parse(File.ReadAllBytes(mappingPath))
            .EnumerateObject().ToDictionary(p => p.Name,
                p => p.Value.GetString() ?? throw new ContractException("Mapping values must be job names."),
                StringComparer.Ordinal);
        var c = ContractStore.Parse(File.ReadAllBytes(contextPath));
        string Text(string key) => c.GetProperty(key).GetString() ??
            throw new ContractException("Context field must be a string: " + key);
        bool Flag(string key) => c.TryGetProperty(key, out var v) && v.GetBoolean();
        var context = new CiImportContext(
            Text("project_id"), Text("subject_ref"), Text("revision"), Text("environment"),
            Text("actor_ref"), Text("inspector_ref"), Text("inspected_at"),
            Flag("origin_checked"), Flag("independence_checked"), Text("retention_policy_ref"));
        var imported = GitHubActionsEvidenceImporter.Import(jobs, mapping, context);
        output.WriteLine(imported.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        return 0;
    }
}
