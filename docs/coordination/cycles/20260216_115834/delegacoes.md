# Ciclo de Comparacao - 20260216_115834

## Aplicacoes abertas
- Legado: $LegacyExePath
- Novo: $NewExePath

## Checklist de comparacao
- [ ] Fluxo de inicializacao e conexao com modulo
- [ ] Selecao de frente/regiao e efeitos em tela
- [ ] Lista/grade de equipamentos e estados operacionais
- [ ] Comportamento do painel de mapa/talhao
- [ ] Console de tramas/comandos e atualizacao em tempo real
- [ ] Persistencia local de sessao e logs
- [ ] Diferencas de navegacao/atalhos/comandos

## Gaps encontrados
| severidade | gap | evidencia | agente dono | criterio de aceite |
|---|---|---|---|---|
| alta | preencher | screenshot/log | Front-end/Backend/etc | comportamento equivalente |

## Resultado do ciclo
- Status: em andamento
- Pronto para nova iteracao: 
ao
"@ | Set-Content docs\coordination\cycles\20260216_115834\comparacao.md

@"
# Delegacoes - ciclo 20260216_115834

## Front-end
- Replicar componentes faltantes da UI original.

## Backend
- Implementar regras/fluxos faltantes identificados no ciclo.

## Database
- Ajustar esquema/queries para suportar os gaps do ciclo.

## Tester
- Criar testes de regressao para cada gap fechado.

## ER-Mapper
- Refinar mapeamento das funcionalidades faltantes.

## ER-Validator
- Auditar se os gaps marcados como fechados estao realmente equivalentes.
