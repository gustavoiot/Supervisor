# Ciclo de Comparacao - 20260216_121014

## Aplicacoes abertas
- Legado: C:\Users\GustavoMotaTeixeira\Desktop\Supervisor\Supervisor_app.exe
- Novo: Supervisor.Maui\bin\Debug\net9.0-windows10.0.19041.0\win10-x64\Supervisor.Maui.exe

## Entregas executadas neste ciclo (trabalho real)
- Front-end:
  - selecao de equipamento ativa no grid;
  - painel de detalhe com metricas do bloco `C:<equipamento>`;
  - barra de status operacional no rodape (modulo/cobertura/db/sessao).
- Backend:
  - estado de sessao de modulo (`ModuleSessionService`);
  - parser dedicado de metricas detalhadas (`EquipmentDetailParser`).
- Database:
  - tabela de sessao (`sessions`);
  - tabela de resumo por equipamento (`equipment_summary`);
  - metodos de start/finish de sessao e upsert de resumo.
- Tester:
  - testes para sessao de modulo;
  - testes do parser de bloco `C:`;
  - testes de persistencia agregada (sessao + resumo).

## Checklist de comparacao
- [x] Fluxo de inicializacao e conexao com modulo (simulado, com estados)
- [x] Selecao de frente/regiao e efeitos em tela
- [x] Lista/grade de equipamentos e estados operacionais
- [x] Console de tramas/comandos e atualizacao
- [x] Persistencia local de sessao e logs
- [ ] Comportamento de mapa/talhao equivalente ao legado
- [ ] Integracao serial/XBee real
- [ ] Semantica final das familias ZIG3*

## Gaps ativos
| severidade | gap | agente dono | criterio de aceite |
|---|---|---|---|
| alta | Integracao serial/XBee real e ciclo de reconexao | Backend | Sessao conecta/recupera/erro igual ao legado |
| alta | Semantica final de tramas ZIG3* | ER-Mapper + ER-Validator | Matriz de comando fechada por evidencia |
| media | Renderizacao e interacao de mapa/talhao com foco em equipamento | Front-end + Backend | Mapa operacional com correlacao de equipamento |
| media | Auditoria de sessao cruzando log cru e resumo por equipamento | Database + Tester | Consultas e testes cobrindo consistencia |

## Resultado do ciclo
- Status: em andamento
- Pronto para nova iteracao: sim
