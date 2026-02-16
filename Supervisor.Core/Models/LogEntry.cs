namespace Supervisor.Core.Models;

public sealed class LogEntry
{
    public TimeOnly? Time { get; init; }
    public string SourceAddress { get; init; } = string.Empty;
    public string MessageType { get; init; } = string.Empty;
    public string Payload { get; init; } = string.Empty;
    public bool IsCommand { get; init; }
}
