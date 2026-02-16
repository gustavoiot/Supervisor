using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed class TelemetryAnalyzer
{
    public TelemetrySnapshot BuildSnapshot(IReadOnlyList<LogEntry> entries)
    {
        var byType = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var byEquipment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in entries)
        {
            if (string.IsNullOrWhiteSpace(entry.MessageType))
            {
                continue;
            }

            byType[entry.MessageType] = byType.TryGetValue(entry.MessageType, out var count) ? count + 1 : 1;

            var equipment = TryExtractEquipment(entry);
            if (!string.IsNullOrEmpty(equipment))
            {
                byEquipment[equipment] = entry.MessageType;
            }
        }

        return new TelemetrySnapshot
        {
            TotalEntries = entries.Count,
            CountByMessageType = byType,
            LastKnownByEquipment = byEquipment
        };
    }

    private static string TryExtractEquipment(LogEntry entry)
    {
        var chunks = entry.Payload.Split(',', StringSplitOptions.TrimEntries);
        if (chunks.Length < 2)
        {
            return string.Empty;
        }

        if (entry.MessageType.Equals("ZIG1Q", StringComparison.OrdinalIgnoreCase) ||
            entry.MessageType.Equals("ZIG2Q", StringComparison.OrdinalIgnoreCase) ||
            entry.MessageType.Equals("ZIG10", StringComparison.OrdinalIgnoreCase) ||
            entry.MessageType.Equals("ZIG14", StringComparison.OrdinalIgnoreCase) ||
            entry.MessageType.Equals("ZIG19", StringComparison.OrdinalIgnoreCase) ||
            entry.MessageType.Equals("ZIG26", StringComparison.OrdinalIgnoreCase))
        {
            return chunks[1];
        }

        if (entry.MessageType.StartsWith("C:", StringComparison.OrdinalIgnoreCase))
        {
            return entry.MessageType[2..];
        }

        return string.Empty;
    }
}
