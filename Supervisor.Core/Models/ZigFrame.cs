namespace Supervisor.Core.Models;

public sealed class ZigFrame
{
    public string MessageType { get; init; } = string.Empty;
    public IReadOnlyList<string> Fields { get; init; } = Array.Empty<string>();
    public string RawPayload { get; init; } = string.Empty;
}
