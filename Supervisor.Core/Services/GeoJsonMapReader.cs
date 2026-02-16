using System.Text.Json;
using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed class GeoJsonMapReader
{
    public MapSummary ReadSummary(string geoJsonContent)
    {
        using var doc = JsonDocument.Parse(geoJsonContent);
        var root = doc.RootElement;

        if (!root.TryGetProperty("features", out var features) || features.ValueKind != JsonValueKind.Array)
        {
            return new MapSummary();
        }

        var fazendas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var talhoes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var count = 0;

        foreach (var feature in features.EnumerateArray())
        {
            count++;

            if (!feature.TryGetProperty("properties", out var properties) ||
                properties.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            TryAdd(properties, "fazenda", fazendas);
            TryAdd(properties, "FarmName", fazendas);
            TryAdd(properties, "talhao", talhoes);
            TryAdd(properties, "Field", talhoes);
        }

        return new MapSummary
        {
            FeatureCount = count,
            UniqueFazendaCount = fazendas.Count,
            UniqueTalhaoCount = talhoes.Count,
            SampleFazendas = fazendas.Take(10).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList()
        };
    }

    private static void TryAdd(JsonElement properties, string name, ISet<string> target)
    {
        if (!properties.TryGetProperty(name, out var value))
        {
            return;
        }

        var text = value.GetRawText().Trim('"', ' ', '\t', '\r', '\n');
        if (!string.IsNullOrWhiteSpace(text))
        {
            target.Add(text);
        }
    }
}
