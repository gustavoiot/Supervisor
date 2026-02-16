using System.Globalization;
using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed class ZigEquipmentPositionService
{
    public IReadOnlyList<EquipmentPosition> ExtractLatestPositions(IReadOnlyList<LogEntry> entries)
    {
        var byEquipment = new Dictionary<string, EquipmentPosition>(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in entries)
        {
            if (!entry.MessageType.Equals("ZIG1Q", StringComparison.OrdinalIgnoreCase) &&
                !entry.MessageType.Equals("ZIG2Q", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var parts = entry.Payload.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length < 6)
            {
                continue;
            }

            var equipmentId = parts[1];
            if (string.IsNullOrWhiteSpace(equipmentId))
            {
                continue;
            }

            if (!TryParseNmeaLike(parts[2], isLatitude: true, out var latitude) ||
                !TryParseNmeaLike(parts[3], isLatitude: false, out var longitude))
            {
                continue;
            }

            // Cenário Supervisor BR: coordenadas de campo observadas em hemisfério sul/oeste.
            latitude = -Math.Abs(latitude);
            longitude = -Math.Abs(longitude);

            byEquipment[equipmentId] = new EquipmentPosition
            {
                EquipmentId = equipmentId,
                SourceMessageType = parts[0],
                Latitude = latitude,
                Longitude = longitude,
                Heading = parts[4],
                State = parts[5],
                LastSeen = entry.Time
            };
        }

        return byEquipment.Values
            .OrderBy(x => x.EquipmentId, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool TryParseNmeaLike(string raw, bool isLatitude, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
        {
            return false;
        }

        var degrees = isLatitude ? Math.Floor(parsed / 100d) : Math.Floor(parsed / 100d);
        var minutes = parsed - (degrees * 100d);
        value = degrees + (minutes / 60d);
        return true;
    }
}
