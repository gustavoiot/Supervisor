namespace Supervisor.Core.Models;

public sealed class TelemetrySnapshot
{
    public int TotalEntries { get; init; }
    public IReadOnlyDictionary<string, int> CountByMessageType { get; init; } =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyDictionary<string, string> LastKnownByEquipment { get; init; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}
