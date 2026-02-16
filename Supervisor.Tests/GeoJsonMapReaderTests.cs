using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class GeoJsonMapReaderTests
{
    [Fact]
    public void ReadSummary_ShouldComputeFeatureAndDomainCounts()
    {
        const string geoJson = """
            {
              "type": "FeatureCollection",
              "features": [
                {
                  "type": "Feature",
                  "properties": { "fazenda": "1780", "talhao": "13" }
                },
                {
                  "type": "Feature",
                  "properties": { "FarmName": "AGUA BRANCA", "Field": "0014" }
                }
              ]
            }
            """;

        var reader = new GeoJsonMapReader();
        var summary = reader.ReadSummary(geoJson);

        Assert.Equal(2, summary.FeatureCount);
        Assert.Equal(2, summary.UniqueFazendaCount);
        Assert.Equal(2, summary.UniqueTalhaoCount);
    }
}
