using Supervisor.Core.Models;
using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class TelemetryStoreTests
{
    [Fact]
    public async Task SaveEntriesAsync_ShouldPersistRows()
    {
        var path = Path.Combine(Path.GetTempPath(), $"supervisor-tests-{Guid.NewGuid():N}.db");
        var store = new TelemetryStore(path);

        try
        {
            await store.InitializeAsync();
            await store.SaveEntriesAsync(new[]
            {
                new LogEntry { MessageType = "ZIG1Q", Payload = "ZIG1Q,100" },
                new LogEntry { MessageType = "ZIG2Q", Payload = "ZIG2Q,200" }
            });

            var count = await store.CountAsync();
            Assert.Equal(2, count);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public async Task SessionAndSummary_ShouldPersistAggregates()
    {
        var path = Path.Combine(Path.GetTempPath(), $"supervisor-tests-{Guid.NewGuid():N}.db");
        var store = new TelemetryStore(path);

        try
        {
            await store.InitializeAsync();
            var sessionId = await store.StartSessionAsync("54", "BR", "AUTO");
            await store.UpsertEquipmentSummaryAsync("102144", "ZIG1Q", "2135.31", "04940.48", "355.0", "E", "13:47:10");
            await store.UpsertEquipmentSummaryAsync("102144", "ZIG2Q", "2135.32", "04940.49", "356.0", "M", "13:48:10");
            await store.FinishSessionAsync(sessionId, "loaded");

            var summaryCount = await store.CountEquipmentSummaryAsync();
            Assert.Equal(1, summaryCount);
            Assert.True(sessionId > 0);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
