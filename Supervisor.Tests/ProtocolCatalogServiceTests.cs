using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class ProtocolCatalogServiceTests
{
    [Fact]
    public void ValidateCoverage_ShouldReturnMatchedAndUnknown()
    {
        var service = new ProtocolCatalogService();
        var catalog = service.GetBaselineCatalog();

        var coverage = service.ValidateCoverage(catalog, new[] { "ZIG1Q", "ZIG2Q", "ZIGCR", "ZIG3P" });

        Assert.True(coverage.MatchedCount >= 3);
        Assert.Contains("ZIG3P", coverage.UnknownInCatalog);
    }
}
