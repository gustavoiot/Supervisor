namespace Supervisor.Core.Models;

public sealed class ProtocolCoverage
{
    public int CatalogCount { get; init; }
    public int ObservedCount { get; init; }
    public int MatchedCount { get; init; }
    public IReadOnlyList<string> MissingInLog { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> UnknownInCatalog { get; init; } = Array.Empty<string>();
}
