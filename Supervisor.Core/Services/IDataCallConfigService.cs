using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public interface IDataCallConfigService
{
    bool IsConnected { get; }
    string ConnectedPort { get; }
    Task<IReadOnlyList<string>> GetAvailablePortsAsync(CancellationToken cancellationToken = default);
    Task ConnectAsync(string portName, CancellationToken cancellationToken = default);
    Task<DataCallCommandResult> ReadCurrentNetworkIdAsync(CancellationToken cancellationToken = default);
    Task<DataCallCommandResult> SaveNetworkIdAsync(string newNetworkIdHex, CancellationToken cancellationToken = default);
}
