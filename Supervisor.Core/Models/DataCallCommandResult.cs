namespace Supervisor.Core.Models;

public sealed class DataCallCommandResult
{
    public string PortName { get; init; } = string.Empty;
    public string NetworkId { get; init; } = string.Empty;
    public string TxHex { get; init; } = string.Empty;
    public string RxHex { get; init; } = string.Empty;
}
