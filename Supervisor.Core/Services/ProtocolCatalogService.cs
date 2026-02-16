using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed class ProtocolCatalogService
{
    public IReadOnlyList<ProtocolCommandDefinition> GetBaselineCatalog()
    {
        return
        [
            new ProtocolCommandDefinition
            {
                Command = "ZIGQC",
                Confidence = "confirmed",
                Purpose = "consulta/atualizacao de equipamentos da frente",
                Evidence = "logs com comando [comando] ... ZIGQC,<frente>"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIG1Q",
                Confidence = "confirmed",
                Purpose = "telemetria ciclica de equipamento",
                Evidence = "alta recorrencia em LOGZB_* e campos de posicao/estado"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIG2Q",
                Confidence = "confirmed",
                Purpose = "telemetria ciclica de equipamento",
                Evidence = "alta recorrencia em LOGZB_* e campos de posicao/estado"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIGCR",
                Confidence = "confirmed",
                Purpose = "heartbeat/status de cluster",
                Evidence = "recorrencia continua em janelas curtas"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIG10",
                Confidence = "inferred-high",
                Purpose = "envio de efetivo/indicador operacional",
                Evidence = "correlacao de planilha M2M e ocorrencias de log"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIG14",
                Confidence = "inferred-high",
                Purpose = "pedido de transbordo (cenario A)",
                Evidence = "mapeamento funcional + planilha M2M"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIG19",
                Confidence = "inferred-high",
                Purpose = "pedido de transbordo (cenario B)",
                Evidence = "mapeamento funcional + planilha M2M"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIG16",
                Confidence = "inferred-high",
                Purpose = "aceite de transbordo",
                Evidence = "mapeamento funcional + planilha M2M"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIG22",
                Confidence = "inferred-high",
                Purpose = "efetivo/identificacao de carreta",
                Evidence = "planilha M2M + ocorrencias em log"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIG26",
                Confidence = "inferred-high",
                Purpose = "status especializado de maquina",
                Evidence = "ocorrencia recorrente em log com equipamento"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIG29",
                Confidence = "inferred",
                Purpose = "mensagem especializada",
                Evidence = "recorrencia em log sem semantica completa fechada"
            },
            new ProtocolCommandDefinition
            {
                Command = "ZIGB6",
                Confidence = "inferred",
                Purpose = "mensagem de estado do modulo",
                Evidence = "ocorrencia periodica com endereco do modulo"
            }
        ];
    }

    public ProtocolCoverage ValidateCoverage(
        IReadOnlyList<ProtocolCommandDefinition> catalog,
        IReadOnlyCollection<string> observedTypes)
    {
        var catalogSet = new HashSet<string>(catalog.Select(c => c.Command), StringComparer.OrdinalIgnoreCase);
        var observedSet = new HashSet<string>(observedTypes, StringComparer.OrdinalIgnoreCase);

        var missingInLog = catalogSet.Except(observedSet, StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var unknownInCatalog = observedSet
            .Where(x => x.StartsWith("ZIG", StringComparison.OrdinalIgnoreCase))
            .Except(catalogSet, StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new ProtocolCoverage
        {
            CatalogCount = catalogSet.Count,
            ObservedCount = observedSet.Count,
            MatchedCount = catalogSet.Intersect(observedSet, StringComparer.OrdinalIgnoreCase).Count(),
            MissingInLog = missingInLog,
            UnknownInCatalog = unknownInCatalog
        };
    }
}
