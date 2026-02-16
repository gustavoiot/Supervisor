---
name: supervisor-mapeamento-tecnico
description: Base de engenharia reversa do Supervisor App para analise funcional, entendimento de protocolo ZIG/XBee, diagnostico de telemetria de frota, correlacao com mapas de talhao/fazenda e planejamento de validacao em campo. Use quando precisar explicar funcionamento da aplicacao Supervisor, fluxo de inicializacao, tramas e riscos tecnicos sem codigo-fonte.
---

# Supervisor Mapeamento Tecnico

Use esta skill para analisar e responder sobre o comportamento do `Supervisor_app.exe` com fidelidade as evidencias levantadas.

## Fluxo recomendado

1. Ler `references/supervisor-mapeamento-funcional-completo.md`.
2. Separar o que esta `confirmado` do que esta `inferido`.
3. Quando houver duvida de semantica de trama (`ZIGxx`), nao afirmar como fato sem evidencia de log/campo.
4. Para mudancas ou migracoes, priorizar compatibilidade de protocolo e dos arquivos de configuracao.

## Foco de uso

- Explicar arquitetura funcional da aplicacao Supervisor sem fonte.
- Mapear fluxo de comunicacao XBee/ZIG e ciclo de telemetria.
- Apoiar diagnostico de operacao em campo (frente, talhao, fazenda, estados).
- Planejar testes de validacao com hardware real.
