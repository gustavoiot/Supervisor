using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed class IniReader
{
    public SupervisorParameters ReadParameters(string iniContent)
    {
        var map = ParseSection(iniContent, "Parameters");

        return new SupervisorParameters
        {
            Frente = GetInt(map, "Frente"),
            Fonte = GetInt(map, "Fonte"),
            Idioma = GetInt(map, "Idioma"),
            GmtOffsetHours = GetInt(map, "GMT-HH"),
            Regiao = GetInt(map, "Regiao"),
            ExibeCdc = GetInt(map, "ExibeCDC") == 1
        };
    }

    public IReadOnlyList<OperationDefinition> ReadOperations(string iniContent)
    {
        var sections = ParseSections(iniContent);
        var operations = new List<OperationDefinition>();

        foreach (var (sectionName, values) in sections)
        {
            foreach (var (key, value) in values)
            {
                if (!int.TryParse(key, out var code))
                {
                    continue;
                }

                operations.Add(new OperationDefinition
                {
                    Group = sectionName,
                    Code = code,
                    Description = value.Trim()
                });
            }
        }

        return operations
            .OrderBy(o => o.Group, StringComparer.OrdinalIgnoreCase)
            .ThenBy(o => o.Code)
            .ToList();
    }

    private static int GetInt(IReadOnlyDictionary<string, string> values, string key)
    {
        if (!values.TryGetValue(key, out var raw) || !int.TryParse(raw, out var parsed))
        {
            return 0;
        }

        return parsed;
    }

    private static IReadOnlyDictionary<string, string> ParseSection(string content, string sectionName)
    {
        var sections = ParseSections(content);
        return sections.TryGetValue(sectionName, out var values)
            ? values
            : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

    private static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> ParseSections(string content)
    {
        var result = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        var currentSection = string.Empty;
        var currentValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var rawLine in content.Split('\n'))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith(';') || line.StartsWith('#'))
            {
                continue;
            }

            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                if (!string.IsNullOrEmpty(currentSection))
                {
                    result[currentSection] = new Dictionary<string, string>(currentValues, StringComparer.OrdinalIgnoreCase);
                }

                currentSection = line[1..^1].Trim();
                currentValues.Clear();
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var key = line[..separatorIndex].Trim();
            var value = line[(separatorIndex + 1)..].Trim();
            currentValues[key] = value;
        }

        if (!string.IsNullOrEmpty(currentSection))
        {
            result[currentSection] = currentValues;
        }

        return result;
    }
}
