using Microsoft.Data.Sqlite;
using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed class TelemetryStore
{
    private readonly string _databasePath;

    public TelemetryStore(string databasePath)
    {
        _databasePath = databasePath;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = OpenConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS log_entries (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                event_time TEXT NULL,
                source_address TEXT NOT NULL,
                message_type TEXT NOT NULL,
                payload TEXT NOT NULL,
                is_command INTEGER NOT NULL
            );
            """;

        await command.ExecuteNonQueryAsync(cancellationToken);

        var sessionCommand = connection.CreateCommand();
        sessionCommand.CommandText =
            """
            CREATE TABLE IF NOT EXISTS sessions (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                started_at TEXT NOT NULL,
                finished_at TEXT NULL,
                frente TEXT NOT NULL,
                regiao TEXT NOT NULL,
                porta TEXT NOT NULL,
                status TEXT NOT NULL
            );
            """;
        await sessionCommand.ExecuteNonQueryAsync(cancellationToken);

        var summaryCommand = connection.CreateCommand();
        summaryCommand.CommandText =
            """
            CREATE TABLE IF NOT EXISTS equipment_summary (
                equipment_id TEXT PRIMARY KEY,
                message_type TEXT NOT NULL,
                latitude TEXT NULL,
                longitude TEXT NULL,
                heading TEXT NULL,
                state TEXT NULL,
                last_time TEXT NULL,
                updated_at TEXT NOT NULL
            );
            """;
        await summaryCommand.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task SaveEntriesAsync(IEnumerable<LogEntry> entries, CancellationToken cancellationToken = default)
    {
        await using var connection = OpenConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        foreach (var entry in entries)
        {
            var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                """
                INSERT INTO log_entries (event_time, source_address, message_type, payload, is_command)
                VALUES ($event_time, $source_address, $message_type, $payload, $is_command);
                """;
            command.Parameters.AddWithValue("$event_time", entry.Time?.ToString("HH:mm:ss") ?? string.Empty);
            command.Parameters.AddWithValue("$source_address", entry.SourceAddress);
            command.Parameters.AddWithValue("$message_type", entry.MessageType);
            command.Parameters.AddWithValue("$payload", entry.Payload);
            command.Parameters.AddWithValue("$is_command", entry.IsCommand ? 1 : 0);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        transaction.Commit();
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = OpenConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(1) FROM log_entries;";
        var scalar = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(scalar);
    }

    public async Task<long> StartSessionAsync(
        string frente,
        string regiao,
        string porta,
        CancellationToken cancellationToken = default)
    {
        await using var connection = OpenConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO sessions (started_at, frente, regiao, porta, status)
            VALUES ($started_at, $frente, $regiao, $porta, $status);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("$started_at", DateTime.UtcNow.ToString("O"));
        command.Parameters.AddWithValue("$frente", frente);
        command.Parameters.AddWithValue("$regiao", regiao);
        command.Parameters.AddWithValue("$porta", porta);
        command.Parameters.AddWithValue("$status", "active");

        var scalar = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(scalar);
    }

    public async Task FinishSessionAsync(long sessionId, string status, CancellationToken cancellationToken = default)
    {
        await using var connection = OpenConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE sessions
            SET finished_at = $finished_at,
                status = $status
            WHERE id = $id;
            """;
        command.Parameters.AddWithValue("$finished_at", DateTime.UtcNow.ToString("O"));
        command.Parameters.AddWithValue("$status", status);
        command.Parameters.AddWithValue("$id", sessionId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpsertEquipmentSummaryAsync(
        string equipmentId,
        string messageType,
        string latitude,
        string longitude,
        string heading,
        string state,
        string lastTime,
        CancellationToken cancellationToken = default)
    {
        await using var connection = OpenConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO equipment_summary (equipment_id, message_type, latitude, longitude, heading, state, last_time, updated_at)
            VALUES ($equipment_id, $message_type, $latitude, $longitude, $heading, $state, $last_time, $updated_at)
            ON CONFLICT(equipment_id) DO UPDATE SET
                message_type = excluded.message_type,
                latitude = excluded.latitude,
                longitude = excluded.longitude,
                heading = excluded.heading,
                state = excluded.state,
                last_time = excluded.last_time,
                updated_at = excluded.updated_at;
            """;
        command.Parameters.AddWithValue("$equipment_id", equipmentId);
        command.Parameters.AddWithValue("$message_type", messageType);
        command.Parameters.AddWithValue("$latitude", latitude);
        command.Parameters.AddWithValue("$longitude", longitude);
        command.Parameters.AddWithValue("$heading", heading);
        command.Parameters.AddWithValue("$state", state);
        command.Parameters.AddWithValue("$last_time", lastTime);
        command.Parameters.AddWithValue("$updated_at", DateTime.UtcNow.ToString("O"));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<int> CountEquipmentSummaryAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = OpenConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(1) FROM equipment_summary;";
        var scalar = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(scalar);
    }

    private SqliteConnection OpenConnection()
    {
        return new SqliteConnection($"Data Source={_databasePath};Pooling=False");
    }
}
