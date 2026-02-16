# Coordenacao de Paridade

Este diretorio guarda os ciclos gerados pelo agente coordenador.

## Como rodar um ciclo
No diretorio do repositorio:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/coordinator_cycle.ps1
```

Cada execucao cria:
- `docs/coordination/cycles/<timestamp>/comparacao.md`
- `docs/coordination/cycles/<timestamp>/delegacoes.md`

O fluxo esperado e iterativo: comparar -> delegar -> executar -> validar -> repetir.
