using System.Text.RegularExpressions;
using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed partial class ZigLogReader
{
    public IReadOnlyList<LogEntry> ReadEntries(string logContent)
    {
        var list = new List<LogEntry>();
        foreach (var rawLine in logContent.Split('\n'))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var commandMatch = CommandRegex().Match(line);
            if (commandMatch.Success)
            {
                list.Add(new LogEntry
                {
                    Time = ParseTime(commandMatch.Groups["time"].Value),
                    MessageType = "COMMAND",
                    Payload = commandMatch.Groups["payload"].Value.Trim(),
                    IsCommand = true
                });
                continue;
            }

            var zigMatch = ZigRegex().Match(line);
            if (!zigMatch.Success)
            {
                continue;
            }

            var payload = zigMatch.Groups["payload"].Value.Trim();
            var messageType = payload.Split(',', StringSplitOptions.TrimEntries).FirstOrDefault() ?? string.Empty;

            list.Add(new LogEntry
            {
                Time = ParseTime(zigMatch.Groups["time"].Value),
                SourceAddress = zigMatch.Groups["source"].Value.Trim(),
                MessageType = messageType,
                Payload = payload,
                IsCommand = false
            });
        }

        return list;
    }

    private static TimeOnly? ParseTime(string value)
    {
        return TimeOnly.TryParse(value, out var parsed) ? parsed : null;
    }

    [GeneratedRegex(@"^(?<time>\d{2}:\d{2}:\d{2})\s+\[comando\]\s+(?<payload>.+)$", RegexOptions.IgnoreCase)]
    private static partial Regex CommandRegex();

    [GeneratedRegex(@"^(?<time>\d{2}:\d{2}:\d{2})\s+>>(?<source>[A-F0-9]+)<<\s+(?<payload>.+)$", RegexOptions.IgnoreCase)]
    private static partial Regex ZigRegex();
}
