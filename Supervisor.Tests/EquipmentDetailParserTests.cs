using Supervisor.Core.Models;
using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class EquipmentDetailParserTests
{
    [Fact]
    public void Parse_ShouldExtractKnownMetricsFromCBlock()
    {
        var parser = new EquipmentDetailParser();
        var entry = new LogEntry
        {
            MessageType = "C:102144",
            Payload = "C:102144 Fcorte:54 Sefectivo:780 Smanobra:100 toneladas:280 meta:200 prodinst:1.21,4B"
        };

        var result = parser.Parse(entry);

        Assert.NotNull(result);
        Assert.Equal("102144", result!.EquipmentId);
        Assert.Equal(54, result.Fcorte);
        Assert.Equal(780, result.Sefectivo);
        Assert.Equal(100, result.Smanobra);
        Assert.Equal(280, result.Toneladas);
        Assert.Equal(200, result.Meta);
        Assert.Equal(1.21, result.Prodinst);
    }
}
