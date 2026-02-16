using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class ZigLogReaderTests
{
    [Fact]
    public void ReadEntries_ShouldParseCommandAndPayloadLines()
    {
        const string log = """
            [comando] Solicitando equipamentos configurados na frente [54]: ZIGQC,54
            13:47:10   >>41EBA05D<< ZIG2Q,102605,2134.94206,04940.60394,,F,9190,2022.1513,1,20,55
            13:47:13   >>41EB9DDD<< ZIGCR,54,Z2,00
            """;

        var reader = new ZigLogReader();
        var entries = reader.ReadEntries(log);

        Assert.Equal(2, entries.Count);
        Assert.Equal("ZIG2Q", entries[0].MessageType);
        Assert.Equal("ZIGCR", entries[1].MessageType);
    }

    [Fact]
    public void TelemetryAnalyzer_ShouldAggregateCountsAndEquipment()
    {
        const string log = """
            13:47:10   >>41EBA05D<< ZIG2Q,102605,2134.94206,04940.60394,,F,9190,2022.1513,1,20,55
            13:47:10   >>41EB9A40<< ZIG1Q,102144,2135.31793,04940.48663,,M,1300,88,45
            13:47:13   >>41EB9DDD<< ZIGCR,54,Z2,00
            """;

        var reader = new ZigLogReader();
        var analyzer = new TelemetryAnalyzer();

        var snapshot = analyzer.BuildSnapshot(reader.ReadEntries(log));

        Assert.Equal(3, snapshot.TotalEntries);
        Assert.Equal(1, snapshot.CountByMessageType["ZIG2Q"]);
        Assert.Equal(1, snapshot.CountByMessageType["ZIG1Q"]);
        Assert.Equal(1, snapshot.CountByMessageType["ZIGCR"]);
        Assert.Equal("ZIG2Q", snapshot.LastKnownByEquipment["102605"]);
        Assert.Equal("ZIG1Q", snapshot.LastKnownByEquipment["102144"]);
    }
}
