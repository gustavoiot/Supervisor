using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed class EmulatedDataCallConfigService : IDataCallConfigService
{
    private readonly Dictionary<string, ushort> _networkByPort = new(StringComparer.OrdinalIgnoreCase)
    {
        ["COM1"] = 0x0278,
        ["COM2"] = 0x0278,
        ["COM3"] = 0x0116,
        ["COM4"] = 0x0428,
        ["COM5"] = 0x0278
    };

    public bool IsConnected { get; private set; }
    public string ConnectedPort { get; private set; } = string.Empty;

    public Task<IReadOnlyList<string>> GetAvailablePortsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<string> ports = _networkByPort.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        return Task.FromResult(ports);
    }

    public async Task ConnectAsync(string portName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(portName))
        {
            throw new InvalidOperationException("Porta COM invalida.");
        }

        if (!_networkByPort.ContainsKey(portName))
        {
            _networkByPort[portName] = 0x0278;
        }

        await Task.Delay(180, cancellationToken);
        IsConnected = true;
        ConnectedPort = portName;
    }

    public async Task<DataCallCommandResult> ReadCurrentNetworkIdAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();

        await Task.Delay(140, cancellationToken);
        var network = _networkByPort[ConnectedPort];
        var tx = XBeeFrameBuilder.ToHex(XBeeFrameBuilder.BuildReadNetworkIdFrame());
        var rx = XBeeFrameBuilder.ToHex(XBeeFrameBuilder.BuildReadNetworkIdResponse(network));

        return new DataCallCommandResult
        {
            PortName = ConnectedPort,
            NetworkId = network.ToString("X4"),
            TxHex = tx,
            RxHex = rx
        };
    }

    public async Task<DataCallCommandResult> SaveNetworkIdAsync(string newNetworkIdHex, CancellationToken cancellationToken = default)
    {
        EnsureConnected();

        if (!XBeeFrameBuilder.TryParseNetworkId(newNetworkIdHex, out var newNetworkId))
        {
            throw new InvalidOperationException("Codigo de rede ZigBee invalido. Use hexadecimal de 4 digitos (ex.: 0278).");
        }

        await Task.Delay(200, cancellationToken);
        _networkByPort[ConnectedPort] = newNetworkId;

        var tx = XBeeFrameBuilder.ToHex(XBeeFrameBuilder.BuildSetNetworkIdFrame(newNetworkId));
        var rx = XBeeFrameBuilder.ToHex(XBeeFrameBuilder.BuildWriteNetworkIdResponse());

        return new DataCallCommandResult
        {
            PortName = ConnectedPort,
            NetworkId = newNetworkId.ToString("X4"),
            TxHex = tx,
            RxHex = rx
        };
    }

    private void EnsureConnected()
    {
        if (!IsConnected || string.IsNullOrWhiteSpace(ConnectedPort))
        {
            throw new InvalidOperationException("Datacall nao conectado. Selecione a porta e conecte.");
        }
    }
}
