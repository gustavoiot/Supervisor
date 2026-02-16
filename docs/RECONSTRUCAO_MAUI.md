# Supervisor MAUI - Plano de agentes e entrega

## Agente Front-end
- Missao: reproduzir a experiencia operacional do Supervisor original (estilo desktop tecnico).
- Entrega atual:
  - `Supervisor.Maui/MainPage.xaml`
  - `Supervisor.Maui/MainPage.xaml.cs`
- Layout implementado:
  - barra de conexao do modulo,
  - seletores de frente/regiao/porta,
  - painel de mapa/talhoes,
  - grade de equipamentos em telemetria,
  - console de tramas.

## Agente Backend
- Missao: preparar a base de dominio para incorporar protocolo e regras mapeadas.
- Entrega atual em `Supervisor.Core/Services`:
  - `IniReader`
  - `GeoJsonMapReader`
  - `ZigLogReader`
  - `TelemetryAnalyzer`
  - `SupervisorSnapshotBuilder`
  - `ProtocolCatalogService` (catalogo + cobertura)

## Agente Database
- Missao: persistencia local para auditoria e replay de sessao.
- Entrega atual:
  - `TelemetryStore` (SQLite local)

## Agente Tester
- Missao: garantir regressao minima das camadas criticas.
- Entrega atual em `Supervisor.Tests`:
  - `IniReaderTests`
  - `GeoJsonMapReaderTests`
  - `ZigLogReaderTests`
  - `TelemetryStoreTests`
  - `ProtocolCatalogServiceTests`

## Novo Agente ER-Mapper
- Missao: mapear funcionalidades do `Supervisor_app.exe` sem fonte.
- Definicao: `docs/agents/AGENTE_ER_MAPPER.md`
- Saida: `docs/agents/MAPEAMENTO_FUNCIONAL_SUPERVISOR.md`

## Novo Agente ER-Validator
- Missao: auditar o mapeamento funcional com foco em evidencia.
- Definicao: `docs/agents/AGENTE_ER_VALIDADOR.md`
- Saida: `docs/agents/VALIDACAO_MAPEAMENTO_SUPERVISOR.md`

## Dados legados usados na recriacao
Arquivos em `Supervisor.Maui/Resources/Raw/LegacyData`:
- `parameters.ini`
- `operacoes.ini`
- `map.json`
- `map_eua.json`
- `logzb_060722_165733.txt`

## Limites atuais
- Integracao serial/XBee real ainda nao implementada.
- Semantica completa de todas as tramas `ZIG3*` ainda pendente de campo.
- Para replica visual pixel-perfect da UI FMX original, ainda falta um conjunto de capturas da tela real.
