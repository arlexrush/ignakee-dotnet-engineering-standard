using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Json.Schema;

namespace INES.Conformance;

public sealed class ContractException : Exception
{
    public ContractException(string message) : base(message) { }
}

/// <summary>Reads the versioned contracts from an explicitly selected INES package.</summary>
public sealed class ContractStore
{
    public string Root { get; }

    public ContractStore(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        Root = Path.GetFullPath(root);
    }

    // Only leaf names are accepted when building registry/schema paths.
    public string Asset(string folder, string name)
    {
        if (folder is not ("registry" or "schemas") ||
            string.IsNullOrEmpty(name) || Path.GetFileName(name) != name ||
            name is "." or ".." || name.Contains('\\') || name.Contains('/'))
            throw new ContractException("Invalid package asset name.");
        return Path.Combine(Root, folder, name);
    }

    public JsonElement Load(string path) => Parse(File.ReadAllBytes(path));

    public static JsonElement Parse(ReadOnlySpan<byte> raw)
    {
        using var doc = JsonDocument.Parse(raw.ToArray());
        RejectDuplicateProperties(doc.RootElement);
        return doc.RootElement.Clone();
    }

    private static void RejectDuplicateProperties(JsonElement node)
    {
        if (node.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in node.EnumerateObject())
            {
                if (!names.Add(p.Name))
                    throw new ContractException("Duplicate JSON property.");
                RejectDuplicateProperties(p.Value);
            }
        }
        else if (node.ValueKind == JsonValueKind.Array)
            foreach (var item in node.EnumerateArray()) RejectDuplicateProperties(item);
    }

    public static string Sha256(ReadOnlySpan<byte> bytes) =>
        Convert.ToHexStringLower(SHA256.HashData(bytes));

    public static string Sha256File(string path) => Sha256(File.ReadAllBytes(path));

    public void Validate(string name, JsonElement instance)
    {
        // The schema is a trusted local artifact, not selected by input JSON.
        RejectDuplicateProperties(instance);
        var source = File.ReadAllText(Asset("schemas", name + ".schema.json"));
        var schema = JsonSchema.FromText(source);
        var node = JsonNode.Parse(instance.GetRawText());
        var result = schema.Evaluate(node, new EvaluationOptions
        {
            OutputFormat = OutputFormat.Flag,
            RequireFormatValidation = true
        });
        if (!result.IsValid)
            throw new ContractException("JSON does not satisfy " + name + " schema.");
        using var contract = JsonDocument.Parse(source);
        CheckCalendarDates(contract.RootElement, instance);
    }

    // Supplemental calendar validation for the local contracts (properties, items,
    // nullable date-time anyOf). The schema engine still evaluates all JSON Schema rules.
    private static void CheckCalendarDates(JsonElement schema, JsonElement value)
    {
        if (schema.ValueKind != JsonValueKind.Object) return;
        if (value.ValueKind == JsonValueKind.String &&
            schema.TryGetProperty("format", out var format) && format.GetString() == "date-time")
            _ = JsonAccess.ParseTime(value);
        if (schema.TryGetProperty("properties", out var properties) && value.ValueKind == JsonValueKind.Object)
            foreach (var property in properties.EnumerateObject())
                if (value.TryGetProperty(property.Name, out var item))
                    CheckCalendarDates(property.Value, item);
        if (schema.TryGetProperty("items", out var items) && value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray()) CheckCalendarDates(items, item);
        if (value.ValueKind == JsonValueKind.String && schema.TryGetProperty("anyOf", out var alternatives))
            foreach (var alternative in alternatives.EnumerateArray())
                if (alternative.ValueKind == JsonValueKind.Object &&
                    alternative.TryGetProperty("format", out var candidate) && candidate.GetString() == "date-time")
                    CheckCalendarDates(alternative, value);
    }
}

internal static class JsonAccess
{
    public static string Text(this JsonElement value, string key) =>
        value.GetProperty(key).GetString() ?? throw new ContractException("Expected a string.");
    public static bool Flag(this JsonElement value, string key) => value.GetProperty(key).GetBoolean();
    public static JsonElement[] Items(this JsonElement value, string key) =>
        value.GetProperty(key).EnumerateArray().ToArray();
    public static string[] Strings(this JsonElement value, string key) =>
        value.GetProperty(key).EnumerateArray().Select(x => x.GetString() ??
            throw new ContractException("Expected a string.")).ToArray();
    public static DateTimeOffset Time(this JsonElement value, string key) => ParseTime(value.GetProperty(key));

    public static DateTimeOffset ParseTime(JsonElement value)
    {
        var time = value.GetString() ?? throw new ContractException("Expected a date-time.");
        // RFC 3339 timezone is mandatory. Avoid local-machine-dependent interpretation.
        if ((!time.EndsWith('Z') && !(time.Length >= 6 && time[^6] is '+' or '-' && time[^3] == ':')) ||
            !value.TryGetDateTimeOffset(out var parsed))
            throw new ContractException("Invalid or unsupported date-time; use an ISO 8601 timestamp with timezone.");
        return parsed;
    }

    public static HashSet<string> AsSet(this IEnumerable<string> values) =>
        new(values, StringComparer.Ordinal);

    public static Dictionary<string, JsonElement> Unique(this IEnumerable<JsonElement> items, string key)
    {
        var result = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var item in items)
            if (!result.TryAdd(item.Text(key), item))
                throw new ContractException("Duplicate identifier.");
        return result;
    }
}
