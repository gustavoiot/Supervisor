namespace Supervisor.Core.Models;

public sealed class MapSummary
{
    public int FeatureCount { get; init; }
    public int UniqueFazendaCount { get; init; }
    public int UniqueTalhaoCount { get; init; }
    public IReadOnlyList<string> SampleFazendas { get; init; } = Array.Empty<string>();
}
