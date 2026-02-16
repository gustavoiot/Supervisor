using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed class SupervisorSnapshotBuilder
{
    private readonly IniReader _iniReader = new();
    private readonly GeoJsonMapReader _mapReader = new();
    private readonly ZigLogReader _logReader = new();
    private readonly TelemetryAnalyzer _telemetryAnalyzer = new();

    public SupervisorSnapshot Build(string parametersIni, string operationsIni, string mapJson, string logText)
    {
        var parameters = _iniReader.ReadParameters(parametersIni);
        var operations = _iniReader.ReadOperations(operationsIni);
        var mapSummary = _mapReader.ReadSummary(mapJson);
        var logEntries = _logReader.ReadEntries(logText);
        var telemetry = _telemetryAnalyzer.BuildSnapshot(logEntries);

        return new SupervisorSnapshot
        {
            Parameters = parameters,
            Operations = operations,
            MapSummary = mapSummary,
            Telemetry = telemetry
        };
    }

    public IReadOnlyList<LogEntry> ReadLogEntries(string logText)
    {
        return _logReader.ReadEntries(logText);
    }
}
