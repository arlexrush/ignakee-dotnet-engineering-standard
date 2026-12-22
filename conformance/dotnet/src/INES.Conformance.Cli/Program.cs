using System.Text.Json;
using INES.Conformance;

return Command.Run(args, Console.Out, Console.Error);

public static class Command
{
    /// <summary>Exit code 0: compliant, 1: non-compliant or incomplete, 2: invalid input.</summary>
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Length != 3 || args[0] != "--root" || args[1].Length == 0 || args[2].Length == 0)
        {
            error.WriteLine("Usage: INES.Conformance.Cli --root <INES package root> <assessment.json>");
            return 2;
        }
        try
        {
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
            error.WriteLine("Invalid assessment or INES package.");
            return 2;
        }
    }
}
