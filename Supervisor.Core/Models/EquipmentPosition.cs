namespace Supervisor.Core.Models;

public sealed class EquipmentPosition
{
    public string EquipmentId { get; init; } = string.Empty;
    public string SourceMessageType { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string State { get; init; } = string.Empty;
    public string Heading { get; init; } = string.Empty;
    public TimeOnly? LastSeen { get; init; }
}
