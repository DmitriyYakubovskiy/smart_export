using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using smart_export.Entities;

namespace smart_export.Services;

public static class AnamnesisValidationService
{
    private static readonly IReadOnlyDictionary<string, (decimal Min, decimal Max)> NumericRanges =
        new Dictionary<string, (decimal Min, decimal Max)>(StringComparer.OrdinalIgnoreCase)
        {
            ["HeightCm"] = (50m, 250m),
            ["WeightKg"] = (2m, 400m),
            ["Bmi"] = (8m, 100m),
            ["Temperature"] = (30m, 45m),
            ["Spo2"] = (30m, 100m),
            ["TotalCholesterol"] = (0.5m, 25m),
            ["Ldl"] = (0.1m, 20m),
            ["Hdl"] = (0.1m, 5m),
            ["Triglycerides"] = (0.1m, 50m),
            ["Creatinine"] = (0.1m, 10000m),
            ["UricAcid"] = (50m, 1500m),
            ["Hba1c"] = (2m, 25m),
            ["Glucose"] = (0.5m, 60m),
        };

    private static readonly string[] JsonArrayFields =
    [
        "PastDiseases",
        "Operations",
        "FamilyHistory",
        "Complaints",
    ];

    private static readonly string[] JsonObjectArrayFields =
    [
        "InstrumentalStudies",
        "ChestStudies",
    ];

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static List<string> GetInvalidColumns(StructuredAnamnesis anamnesis)
    {
        var invalidColumns = new List<string>();

        foreach (var (fieldKey, range) in NumericRanges)
        {
            var property = typeof(StructuredAnamnesis).GetProperty(fieldKey, BindingFlags.Public | BindingFlags.Instance);
            var value = property?.GetValue(anamnesis);

            if (value == null)
            {
                continue;
            }

            var numericValue = Convert.ToDecimal(value);

            if (numericValue < range.Min || numericValue > range.Max)
            {
                invalidColumns.Add(fieldKey);
            }
        }

        if (!ValidateMedicationJson(anamnesis.Medications))
        {
            invalidColumns.Add(nameof(StructuredAnamnesis.Medications));
        }

        foreach (var fieldKey in JsonArrayFields)
        {
            if (!ValidateStringArrayJson(GetStringValue(anamnesis, fieldKey)))
            {
                invalidColumns.Add(fieldKey);
            }
        }

        foreach (var fieldKey in JsonObjectArrayFields)
        {
            if (!ValidateObjectArrayJson(GetStringValue(anamnesis, fieldKey)))
            {
                invalidColumns.Add(fieldKey);
            }
        }

        return invalidColumns
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static bool RequiresReview(StructuredAnamnesis anamnesis, IReadOnlyCollection<string> invalidColumns)
    {
        if (invalidColumns.Count == 0)
        {
            return false;
        }

        if (!anamnesis.ReviewApprovedAtUtc.HasValue)
        {
            return true;
        }

        var approvedSnapshot = ParseStoredInvalidColumns(anamnesis.InvalidColumnsJson);

        return !approvedSnapshot.SequenceEqual(
            invalidColumns.OrderBy(x => x, StringComparer.OrdinalIgnoreCase),
            StringComparer.OrdinalIgnoreCase);
    }

    public static string SerializeInvalidColumns(IReadOnlyCollection<string> invalidColumns)
    {
        return JsonSerializer.Serialize(
            invalidColumns
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .ToArray(),
            JsonOptions);
    }

    private static IReadOnlyList<string> ParseStoredInvalidColumns(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json, JsonOptions)?
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .ToList() ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static string? GetStringValue(StructuredAnamnesis anamnesis, string fieldKey)
    {
        var property = typeof(StructuredAnamnesis).GetProperty(fieldKey, BindingFlags.Public | BindingFlags.Instance);
        return property?.GetValue(anamnesis) as string;
    }

    private static bool ValidateMedicationJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return true;
        }

        try
        {
            var node = JsonNode.Parse(json);

            if (node is not JsonArray array)
            {
                return false;
            }

            foreach (var item in array)
            {
                if (item is not JsonObject obj)
                {
                    return false;
                }

                var name = obj["название"]?.GetValue<string>()?.Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    return false;
                }
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool ValidateStringArrayJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return true;
        }

        try
        {
            return JsonNode.Parse(json) is JsonArray;
        }
        catch
        {
            return false;
        }
    }

    private static bool ValidateObjectArrayJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return true;
        }

        try
        {
            var node = JsonNode.Parse(json);

            if (node is not JsonArray array)
            {
                return false;
            }

            return array.All(item => item is JsonObject);
        }
        catch
        {
            return false;
        }
    }
}
