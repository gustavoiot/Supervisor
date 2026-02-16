namespace Supervisor.Core.Models;

public sealed class OperationDefinition
{
    public required string Group { get; init; }
    public int Code { get; init; }
    public required string Description { get; init; }
}
