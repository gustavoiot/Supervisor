using System.Text.RegularExpressions;
using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed partial class EquipmentDetailParser
{
    public EquipmentDetailRecord? Parse(LogEntry entry)
    {
        if (!entry.MessageType.StartsWith("C:", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var equipmentId = entry.MessageType[2..].Trim();
        if (string.IsNullOrWhiteSpace(equipmentId))
        {
            return null;
        }

        return new EquipmentDetailRecord
        {
            EquipmentId = equipmentId,
            Fcorte = TryGetInt(entry.Payload, "Fcorte"),
            Sefectivo = TryGetInt(entry.Payload, "Sefectivo"),
            Smanobra = TryGetInt(entry.Payload, "Smanobra"),
            Toneladas = TryGetInt(entry.Payload, "toneladas"),
            Meta = TryGetInt(entry.Payload, "meta"),
            Prodinst = TryGetDouble(entry.Payload, "prodinst")
        };
    }

    private static int? TryGetInt(string payload, string key)
    {
        var match = KeyValueRegex().Matches(payload)
            .Cast<Match>()
            .FirstOrDefault(m => m.Groups["key"].Value.Equals(key, StringComparison.OrdinalIgnoreCase));

        if (match is null)
        {
            return null;
        }

        var raw = match.Groups["value"].Value;
        if (raw.Contains(','))
        {
            raw = raw[..raw.IndexOf(',')];
        }

        return int.TryParse(raw, out var value) ? value : null;
    }

    private static double? TryGetDouble(string payload, string key)
    {
        var match = KeyValueRegex().Matches(payload)
            .Cast<Match>()
            .FirstOrDefault(m => m.Groups["key"].Value.Equals(key, StringComparison.OrdinalIgnoreCase));

        if (match is null)
        {
            return null;
        }

        var raw = match.Groups["value"].Value;
        if (raw.Contains(','))
        {
            raw = raw[..raw.IndexOf(',')];
        }

        return double.TryParse(raw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
    }

    [GeneratedRegex(@"(?<key>[A-Za-z\+\-_]+):(?<value>[^\s]+)", RegexOptions.Compiled)]
    private static partial Regex KeyValueRegex();
}
