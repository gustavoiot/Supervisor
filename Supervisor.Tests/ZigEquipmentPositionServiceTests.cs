using Supervisor.Core.Models;
using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class ZigEquipmentPositionServiceTests
{
    [Fact]
    public void ExtractLatestPositions_ShouldReturnDistinctEquipmentPositions()
    {
        var service = new ZigEquipmentPositionService();
        var entries = new List<LogEntry>
        {
            new() { MessageType = "ZIG1Q", Payload = "ZIG1Q,102144,2135.31793,04940.48663,355.47,E", Time = TimeOnly.Parse("13:47:10") },
            new() { MessageType = "ZIG2Q", Payload = "ZIG2Q,102605,2134.94206,04940.60394,174.0,F", Time = TimeOnly.Parse("13:47:11") },
            new() { MessageType = "ZIG1Q", Payload = "ZIG1Q,102144,2135.32000,04940.48000,355.00,M", Time = TimeOnly.Parse("13:48:10") }
        };

        var result = service.ExtractLatestPositions(entries);

        Assert.Equal(2, result.Count);
        var equip = result.First(x => x.EquipmentId == "102144");
        Assert.Equal("M", equip.State);
        Assert.True(equip.Latitude < 0);
        Assert.True(equip.Longitude < 0);
    }
}
