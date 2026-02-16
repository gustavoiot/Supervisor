# MAPEAMENTO SUPERVISOR APP - FASE 2

## 1. Escopo e premissas

Este documento consolida a fase 2 de levantamento funcional da aplicacao `Supervisor_app.exe`
sem codigo-fonte, com base em:

- analise estatica do executavel;
- analise dinamica controlada em execucao real;
- correlacao com arquivos de configuracao, mapa e logs historicos.

Objetivo: mapear como o Supervisor funciona na pratica, quais funcoes estao comprovadas,
quais permanecem inferidas, e quais pontos exigem validacao com hardware/campo.

## 2. Evidencias tecnicas coletadas

## 2.1 Binario principal

- Caminho: `C:\Users\GustavoMotaTeixeira\Desktop\Supervisor\Supervisor_app.exe`
- Tamanho: `58.335.277` bytes
- LastWriteTime: `2024-01-05 15:15:57`
- SHA-256: `35650C0A96930824E30E33E0FC44C1431213834B0A65B128EF48ACAFC13FBFC2`
- Assinatura digital: `NotSigned`
- PE: `PE32` (x86), `Machine 0x014C`, 12 sections
- Janela principal em runtime: `Supervisor Application 6.0`

## 2.2 Stack de runtime inferida

- Aplicacao nativa (nao .NET)
- Evidencia forte de Delphi/FireMonkey (FMX), por strings de runtime e classe da janela:
  - classe da janela: `TFMAppClass`
  - diversos simbolos `FMX.*`, `TBitmap*`, `Winapi.*`, RTTI do Delphi

## 2.3 Bibliotecas importadas relevantes

DLLs importadas identificadas no PE:

- `ws2_32.dll`, `winhttp.dll`, `wininet.dll` (rede)
- `user32.dll`, `gdi32.dll`, `comctl32.dll`, `comdlg32.dll` (UI)
- `ole32.dll`, `oleaut32.dll`, `shell32.dll`, `advapi32.dll`, `version.dll`

## 2.4 Estrutura de arquivos observada

Pasta base: `C:\Users\GustavoMotaTeixeira\Desktop\Supervisor`

- `Supervisor_app.exe`
- `parameters.ini`
- `Operacoes.ini`
- `Map\MAP.json`
- `Map\MAP(eua).json`
- `Logs\LOGZB_*.TXT`

## 3. Modelo funcional da aplicacao

## 3.1 Fluxo macro (confirmado por evidencia)

1. Aplicacao inicia e carrega parametros locais (`parameters.ini`).
2. Carrega base geografica GeoJSON (`Map\*.json`) para contexto de campo/talhao.
3. Inicializa comunicacao com modulo de radio (XBee), com sequencia de comandos AT.
4. Solicita equipamentos de uma "frente" (`ZIGQC`).
5. Recebe telemetria ciclica de maquinas e tratores (`ZIG1Q`, `ZIG2Q`, etc).
6. Em janelas de tempo, consulta detalhamento por equipamento (`[Comando] Consultando : ...`).
7. Registra toda a sessao em log textual `LOGZB_ddmmaa_hhmmss.TXT`.

## 3.2 Configuracao operacional

Arquivo `parameters.ini`:

- `Frente`: frente ativa monitorada
- `Fonte`: tamanho/fonte visual (provavel UI)
- `Idioma`: idioma da interface/labels
- `GMT-HH`: ajuste de fuso
- `Regiao`: selecao regional (correlacao com mapas BR/EUA)
- `ExibeCDC`: flag de exibicao de elemento operacional (CDC)

Arquivo `Operacoes.ini`:

- Mapeia codigos numericos para operacoes e estados
- Blocos para colheita e transporte
- Ex.: `CUT`, `MAINTENANCE`, `WAITING FOR TRACTOR`, `SAFETY`

## 3.3 Mapa geografico

`Map\MAP.json` e `Map\MAP(eua).json`:

- formato GeoJSON (`FeatureCollection`)
- geometrias `Polygon` e `MultiPolygon`
- propriedades de dominio: `fazenda`, `talhao`, `cd_zona`, `cd_unidade`, `FarmName`, `Field`, `ZoneName`

Conclusao: Supervisor renderiza e/ou usa contexto espacial de talhoes para correlacionar telemetria.

## 3.4 Comunicacao e protocolo de tramas

### 3.4.1 Sequencia de inicializacao (confirmada em log)

Ordem observada:

1. `Conexao com o modulo`
2. `Configuracao API`
3. leitura de endereco alto/baixo do modulo
4. configuracao/leitura de ID de rede
5. `ATNO`
6. `Salvando Configuracoes no Modulo`
7. solicitacao de equipamentos da frente (`ZIGQC`)

### 3.4.2 Tipos de trama mais frequentes (logs reais)

Contagem em amostra de alta atividade (`LOGZB_060722_165733.TXT`):

- `ZIG2Q`: 1448
- `ZIG1Q`: 649
- `ZIGCR`: 379
- `ZIG16`: 86
- `ZIG10`: 79
- `ZIG14`: 73
- `ZIGB6`: 63
- `ZIG29`: 62
- `ZIG26`: 55

### 3.4.3 Interpretacao funcional (confirmado/inferido)

- `ZIGQC`: consulta/atualizacao de equipamentos configurados na frente (confirmado)
- `ZIG1Q` e `ZIG2Q`: telemetria periodica de equipamentos (confirmado)
  - contemos ID, coordenadas, heading, estado operacional
- `ZIGCR`: heartbeat/status de cluster/canal (confirmado por recorrencia e formato)
- `ZIG10`, `ZIG14`, `ZIG16`, `ZIG19`, `ZIG22`, `ZIG26`, `ZIG29`, `ZIG3*`: mensagens especializadas
  de status, associacao, produtividade ou metadados de operacao (inferido)
- linhas `C:<equipamento> Fcorte:...`: bloco de diagnostico/indicadores detalhados por maquina (confirmado)

### 3.4.4 Indicadores operacionais observados nos logs

Exemplos de campos:

- `Fcorte`, `Sefectivo`, `Smanobra`, `toneladas`, `meta`, `prodinst`, `Ultimo trator`
- sugerem acompanhamento de produtividade e eficiencia em tempo real

## 3.5 Rede e conectividade externa

Durante execucao sem interacao:

- conexoes TCP estabelecidas para `2.17.128.38:443`
- reverse DNS: `a2-17-128-38.deploy.static.akamaitechnologies.com`

Interpretacao:

- app abre sessao HTTPS externa (cdn/servico remoto)
- sem captura de payload nao e possivel afirmar o endpoint logico

## 3.6 Persistencia de logs

Pasta `Logs` contem sessoes completas:

- padrao de nome: `LOGZB_ddmmaa_hhmmss.TXT`
- logs registram comandos enviados, respostas, telemetria, consultas detalhadas

Funcao confirmada:

- trilha de auditoria tecnica e diagnostico de comunicacao/campo.

## 4. Matriz de funcionalidades (fase 2)

## 4.1 Confirmadas

- inicializacao de sessao Supervisor com janela `Supervisor Application 6.0`
- leitura de parametros operacionais (`parameters.ini`)
- leitura de catalogo de operacoes (`Operacoes.ini`)
- carregamento de mapas GeoJSON regionais (`Map\*.json`)
- configuracao de modulo radio XBee (sequencia AT)
- consulta e atualizacao de equipamentos por frente (`ZIGQC`)
- ingestao de telemetria ciclica de equipamentos (`ZIG1Q`, `ZIG2Q`)
- consulta pontual de equipamento (`[Comando] Consultando : <id>`)
- geracao de logs de sessao em TXT
- abertura de conexao HTTPS externa em runtime

## 4.2 Inferidas (alta confianca)

- correlacao de telemetria com talhoes/fazendas em mapa
- suporte multi-regiao via `Regiao` + mapas BR/EUA
- controle de exibicao de elementos por flag (`ExibeCDC`)
- estados operacionais dirigidos por codigos de `Operacoes.ini`

## 4.3 Nao confirmadas nesta fase

- significado preciso de todas as familias `ZIG3*`, `ZIG2L`, `ZIG44`
- todas as telas/botoes da UI (janela custom FMX sem arvore padrao acessivel)
- comportamento com hardware ausente vs presente (modem/radio fisico)
- origem funcional exata da conexao HTTPS (mapa, update, telemetria cloud, etc.)

## 5. Riscos e pontos de atencao

- executavel sem assinatura digital (cadeia de confianca fraca)
- protocolo proprietario sem documentacao oficial embutida
- grande dependencia de hardware/campo para reproducao integral
- sem codigo-fonte, alteracoes diretas exigem engenharia reversa binaria profunda

## 6. Plano recomendado para validacao final (campo/lab)

1. Subir ambiente com radio/modulo real e frente de teste.
2. Ativar captura simultanea:
   - log da aplicacao;
   - serial sniffer;
   - captura de rede (tcp/https metadados).
3. Executar roteiro funcional:
   - troca de frente;
   - troca de regiao;
   - consulta pontual de cada equipamento;
   - simulacao de perda/retorno de comunicacao.
4. Classificar cada `ZIGxx` com semantica final validada.
5. Consolidar glossario definitivo de tramas e campos.

## 7. Resultado da fase 2

O Supervisor foi mapeado com boa cobertura funcional de operacao:

- pipeline de inicializacao;
- comunicacao de telemetria;
- persistencia de logs;
- acoplamento com mapas e estados operacionais.

Ainda faltam validacoes dependentes de hardware para fechar 100% da semantica do protocolo.
