# Mapeamento Funcional do Supervisor (ER-Mapper)

## Escopo
Reconstrucao funcional do `Supervisor_app.exe` a partir de evidencias de runtime e arquivos legados.

## Fluxo principal (confirmado)
1. Inicializa sessao e parametros locais (`parameters.ini`).
2. Carrega mapa GeoJSON da regiao (`Map/MAP.json` ou `Map/MAP(eua).json`).
3. Executa bootstrap do modulo XBee via comandos AT.
4. Solicita frente configurada com `ZIGQC`.
5. Recebe telemetria ciclica (`ZIG1Q`, `ZIG2Q`).
6. Dispara consultas pontuais por equipamento (`[Comando] Consultando : <id>` + blocos `C:<id>`).
7. Mantem logging de sessao em `LOGZB_ddmmaa_hhmmss.TXT`.

## Tramas e confianca
- confirmed:
  - `ZIGQC`: consulta/atualizacao de equipamentos por frente.
  - `ZIG1Q`, `ZIG2Q`: telemetria de maquina (id, lat, lon, heading, estado).
  - `ZIGCR`: heartbeat/status.
- inferred-high:
  - `ZIG10`: efetivo/indicador operacional.
  - `ZIG14`, `ZIG19`: pedido de transbordo.
  - `ZIG16`: aceite de transbordo.
  - `ZIG22`, `ZIG26`: mensagens operacionais especializadas.
- inferred:
  - `ZIG29`, `ZIG3*`, `ZIGB6` (semantica parcial sem fechamento completo).

## Parametros de operacao
Arquivo `parameters.ini` (confirmado no pacote):
- `Frente`, `Fonte`, `Idioma`, `GMT-HH`, `Regiao`, `ExibeCDC`.

## Estados operacionais
Arquivo `Operacoes.ini` (confirmado no pacote):
- codigos de corte/transporte/manutencao/seguranca.

## Resultado para migracao
- A UI alvo precisa refletir: conexao modulo, frente ativa, telemetria ao vivo, console de tramas, contexto de mapa.
- A camada de backend precisa preservar parsing de INI, GeoJSON e `LOGZB` antes da integracao serial real.
