# Delegacoes - ciclo 20260216_121014

## Front-end
- Implementar painel de mapa com destaque de equipamento selecionado e contexto de talhao.
- Ajustar interacoes para aproximar comportamento de navegação da UI legada.

## Backend
- Implementar adaptador de comunicacao serial (stub + interface) para conectar pipeline a dados ao vivo.
- Incluir parser/handler para familias de tramas ainda sem cobertura funcional completa.

## Database
- Adicionar relatorio de consistencia entre `log_entries` e `equipment_summary` por sessao.

## Tester
- Criar testes de integracao para fluxo: carregar log -> parse -> resumo -> persistencia.

## ER-Mapper
- Refinar mapeamento de comandos ZIG3* com prioridade nos mais frequentes.

## ER-Validator
- Revisar evidencias dos comandos ZIG3* e classificar confianca por comando.
