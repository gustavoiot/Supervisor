namespace Supervisor.Core.Models;

public sealed class EquipmentDetailRecord
{
    public string EquipmentId { get; init; } = string.Empty;
    public int? Fcorte { get; init; }
    public int? Sefectivo { get; init; }
    public int? Smanobra { get; init; }
    public int? Toneladas { get; init; }
    public int? Meta { get; init; }
    public double? Prodinst { get; init; }
}
