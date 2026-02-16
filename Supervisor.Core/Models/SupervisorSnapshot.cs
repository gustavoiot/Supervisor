namespace Supervisor.Core.Models;

public sealed class SupervisorSnapshot
{
    public SupervisorParameters Parameters { get; init; } = new();
    public IReadOnlyList<OperationDefinition> Operations { get; init; } = Array.Empty<OperationDefinition>();
    public MapSummary MapSummary { get; init; } = new();
    public TelemetrySnapshot Telemetry { get; init; } = new();
}
