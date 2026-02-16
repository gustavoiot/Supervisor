# Supervisor App - Mapeamento funcional completo

## 1) Escopo

Levantamento da aplicacao `Supervisor_app.exe` sem codigo-fonte, a partir de:

- metadados binarios
- execucao controlada
- correlacao com `parameters.ini`, `Operacoes.ini`, `Map/*.json` e `Logs/LOGZB_*.TXT`

## 2) Identidade tecnica

- Executavel nativo Windows x86 (PE32), sem assinatura digital
- Janela principal: `Supervisor Application 6.0`
- Classe de janela: `TFMAppClass`
- Forte evidencia de Delphi/FireMonkey (FMX)

## 3) Estrutura de dados local

## 3.1 Parametros

Arquivo `parameters.ini`:

- `Frente`: frente monitorada
- `Fonte`: parametro visual
- `Idioma`: idioma
- `GMT-HH`: ajuste de fuso
- `Regiao`: chave regional
- `ExibeCDC`: flag de exibicao

## 3.2 Operacoes

Arquivo `Operacoes.ini`:

- mapeia codigos numericos para estados operacionais de colheita e transporte
- inclui estados como `CUT`, `MAINTENANCE`, `WAITING FOR TRACTOR`, `SAFETY`

## 3.3 Mapas

Arquivos `Map/MAP.json` e `Map/MAP(eua).json`:

- GeoJSON (`FeatureCollection`)
- geometria de talhoes/campos (`Polygon`, `MultiPolygon`)
- propriedades: fazenda, zona, talhao, field, unit

## 4) Fluxo operacional inferido

1. inicia app e carrega parametros
2. carrega mapa regional
3. inicializa radio/modulo XBee
4. consulta equipamentos da frente (`ZIGQC`)
5. recebe telemetria ciclica (`ZIG1Q`, `ZIG2Q`, etc.)
6. dispara consultas detalhadas periodicas por equipamento
7. grava sessao em `Logs/LOGZB_*.TXT`

## 5) Protocolo e tramas

## 5.1 Sequencia de bootstrap (confirmada)

- conexao com modulo
- configuracao API
- leitura endereco alto/baixo
- configuracao/leitura ID de rede
- ATNO
- persistencia no modulo
- solicitacao de equipamentos configurados da frente

## 5.2 Tramas frequentes (confirmadas por logs)

- `ZIG2Q`, `ZIG1Q`: telemetria ciclica
- `ZIGQC`: consulta/atualizacao de equipamentos da frente
- `ZIGCR`: sinalizacao de estado/heartbeat
- `ZIG10`, `ZIG14`, `ZIG16`, `ZIG19`, `ZIG22`, `ZIG26`, `ZIG29`, `ZIG3*`: especializadas

## 5.3 Indicadores operacionais observados

Nos blocos detalhados por equipamento aparecem campos como:

- `Fcorte`, `Sefectivo`, `Smanobra`, `toneladas`, `meta`, `prodinst`, `Ultimo trator`

## 6) Conectividade

Durante execucao, conexao HTTPS observada para:

- `2.17.128.38:443` (reverse: `a2-17-128-38.deploy.static.akamaitechnologies.com`)

Interpretacao: app depende de recurso remoto (nao conclusivo sem payload).

## 7) Matriz de confianca

## 7.1 Confirmado

- leitura de INIs
- leitura de mapas GeoJSON
- inicializacao de modulo XBee
- ciclo de consulta de frente e telemetria
- escrita de logs por sessao

## 7.2 Inferido com alta confianca

- correlacao telemetria <-> talhao/fazenda
- operacao multi-regiao
- uso de catalogo de operacoes para estado em UI/relatorio

## 7.3 Aberto

- semantica exata de todas as tramas `ZIG3*` e variantes
- detalhamento de todas as telas/acoes da UI custom FMX
- comportamento integral sem hardware de campo

## 8) Como usar esta referencia em respostas

1. Sempre diferenciar `confirmado` vs `inferido`.
2. Ao explicar uma trama, citar linha de evidencia (tipo de log e exemplo de formato).
3. Para decisoes de engenharia, priorizar compatibilidade com:
   - `parameters.ini`
   - `Operacoes.ini`
   - formatos de mensagens `ZIG*`
   - estrutura GeoJSON atual.
