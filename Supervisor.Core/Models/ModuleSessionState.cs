namespace Supervisor.Core.Models;

public enum ModuleSessionState
{
    Disconnected = 0,
    Connecting = 1,
    Configuring = 2,
    Active = 3,
    Error = 4
}
