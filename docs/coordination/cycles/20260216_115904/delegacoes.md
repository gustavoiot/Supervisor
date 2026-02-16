# Delegacoes - ciclo 20260216_115904

## Front-end
- Ajustar hierarquia visual para aproximar da tela FMX original (proporcoes, densidade, fontes, cores).
- Implementar barra de status inferior com contadores operacionais em tempo real.
- Reproduzir comportamento de foco/selecionar equipamento e destaque visual no painel.

## Backend
- Implementar sessao de bootstrap do modulo (estados: desconectado, conectando, configurando, ativo, erro).
- Adicionar parser dedicado para blocos `C:<equipamento>` e indicadores (`Fcorte`, `Sefectivo`, `toneladas`, `meta`, `prodinst`).
- Evoluir pipeline de comandos (`ZigCommandPipeline`) para handlers reais de `ZIGQC`, `ZIG1Q`, `ZIG2Q`, `ZIGCR`.

## Database
- Criar tabela de sessao (inicio/fim/frente/regiao/porta).
- Criar tabela de metricas por equipamento (ultima amostra consolidada).
- Preparar indices para consulta por tempo/tipo/equipamento.

## Tester
- Criar testes de regressao para parser dos blocos `C:<equipamento>`.
- Cobrir transicoes do estado de conexao do modulo.
- Validar cobertura de protocolo minima por ciclo (falhar quando cobertura baixar).

## ER-Mapper
- Expandir mapeamento de telas/acoes da UI original (menus, botoes, estados visuais).
- Consolidar semantica inferida das tramas `ZIG3*` com prioridade em recorrencia real de log.

## ER-Validator
- Auditar cada item fechado com evidencia de log/screenshot comparativo (legado vs novo).
- Manter lista de bloqueios para paridade funcional final.
