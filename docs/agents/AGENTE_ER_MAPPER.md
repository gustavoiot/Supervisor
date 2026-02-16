# Agente ER-Mapper (engenharia reversa funcional)

## Missao
Mapear de ponta a ponta as funcionalidades do `Supervisor_app.exe` sem codigo-fonte, separando evidencias confirmadas de inferencias.

## Entradas obrigatorias
- `C:/Users/GustavoMotaTeixeira/Desktop/Supervisor/Supervisor_app.exe`
- `parameters.ini`
- `Operacoes.ini`
- `Map/*.json`
- `Logs/LOGZB_*.TXT`
- `Descricao Comunicacao M2M.xlsx` (via extracoes `_zig_excel_*`)

## Saidas obrigatorias
- `docs/agents/MAPEAMENTO_FUNCIONAL_SUPERVISOR.md`
- Matriz de tramas `ZIG*` com confianca (`confirmed`, `inferred-high`, `inferred`).
- Fluxo de inicializacao, ciclo de telemetria e dependencias de campo.

## Regra de rigor
Nunca promover para `confirmed` sem evidencia direta de log/execucao.
