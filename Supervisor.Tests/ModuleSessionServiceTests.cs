using Supervisor.Core.Models;
using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class ModuleSessionServiceTests
{
    [Fact]
    public void ShouldTransitionThroughMainStates()
    {
        var service = new ModuleSessionService();
        Assert.Equal(ModuleSessionState.Disconnected, service.State);

        service.StartConnection();
        Assert.Equal(ModuleSessionState.Connecting, service.State);

        service.MarkApiConfigured();
        Assert.Equal(ModuleSessionState.Configuring, service.State);

        service.MarkActive();
        Assert.Equal(ModuleSessionState.Active, service.State);

        service.MarkError("falha");
        Assert.Equal(ModuleSessionState.Error, service.State);
    }
}
