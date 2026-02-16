namespace Supervisor.Core.Models;

public sealed class SupervisorParameters
{
    public int Frente { get; init; }
    public int Fonte { get; init; }
    public int Idioma { get; init; }
    public int GmtOffsetHours { get; init; }
    public int Regiao { get; init; }
    public bool ExibeCdc { get; init; }
}
