using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class EmulatedDataCallConfigServiceTests
{
    [Fact]
    public async Task ShouldConnectReadAndSaveNetworkId()
    {
        IDataCallConfigService service = new EmulatedDataCallConfigService();

        var ports = await service.GetAvailablePortsAsync();
        Assert.NotEmpty(ports);

        await service.ConnectAsync(ports[0]);
        var read = await service.ReadCurrentNetworkIdAsync();

        Assert.True(service.IsConnected);
        Assert.Equal(4, read.NetworkId.Length);
        Assert.StartsWith("7E", read.TxHex);
        Assert.StartsWith("7E", read.RxHex);

        var save = await service.SaveNetworkIdAsync("0428");
        Assert.Equal("0428", save.NetworkId);
        Assert.Equal("7E0006085249440428EC", save.TxHex);

        var readAfter = await service.ReadCurrentNetworkIdAsync();
        Assert.Equal("0428", readAfter.NetworkId);
    }
}
