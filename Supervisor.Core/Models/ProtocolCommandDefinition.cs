namespace Supervisor.Core.Models;

public sealed class ProtocolCommandDefinition
{
    public required string Command { get; init; }
    public required string Confidence { get; init; }
    public required string Purpose { get; init; }
    public required string Evidence { get; init; }
}
