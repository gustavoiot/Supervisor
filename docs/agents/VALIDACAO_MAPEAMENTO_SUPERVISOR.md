# Validacao do Mapeamento (ER-Validator)

## Criterio
Conferir se cada funcionalidade mapeada possui evidencia e se a classificacao de confianca esta coerente.

## Resultado da auditoria
- aprovado:
  - fluxo de bootstrap de modulo XBee.
  - ciclo `ZIGQC` -> `ZIG1Q/ZIG2Q` -> consultas detalhadas.
  - leitura de `parameters.ini`, `Operacoes.ini`, `Map/*.json`.
  - persistencia de logs `LOGZB_*`.
- pendente:
  - semantica final das familias `ZIG3*`.
  - comportamento integral quando hardware real esta ausente.
  - mapeamento visual pixel-perfect da UI original FMX (sem captura oficial da interface original neste repositorio).
- ajustar/refutar:
  - nenhuma contradicao critica encontrada no mapeamento atual.

## Recomendacoes para implementacao
1. Front-end: manter layout operacional desktop (barra de conexao, grade de equipamentos, mapa e console).
2. Backend: criar catalogo de protocolo com nivel de confianca por trama.
3. Database: salvar telemetria crua e agregada para auditoria cruzada.
4. Testes: validar parser de tramas criticas e cobertura do catalogo de protocolo.
