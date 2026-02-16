namespace Supervisor.Maui.ViewModels;

public sealed class EquipmentRow
{
    public string EquipmentId { get; init; } = string.Empty;
    public string MessageType { get; init; } = string.Empty;
    public string Latitude { get; init; } = string.Empty;
    public string Longitude { get; init; } = string.Empty;
    public string Heading { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string LastTime { get; init; } = string.Empty;
}

public sealed class MessageCountRow
{
    public string MessageType { get; init; } = string.Empty;
    public int Count { get; init; }
}

public sealed class LogRow
{
    public string Time { get; init; } = string.Empty;
    public string Source { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string Text { get; init; } = string.Empty;
}
