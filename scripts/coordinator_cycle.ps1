param(
    [string]$LegacyExePath = "C:\Users\GustavoMotaTeixeira\Desktop\Supervisor\Supervisor_app.exe",
    [string]$NewExePath = "Supervisor.Maui\bin\Debug\net9.0-windows10.0.19041.0\win10-x64\Supervisor.Maui.exe"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Ensure-Path {
    param([string]$PathToCheck, [string]$Label)
    if (-not (Test-Path $PathToCheck)) {
        throw "$Label nao encontrado: $PathToCheck"
    }
}

Ensure-Path -PathToCheck $LegacyExePath -Label "Executavel legado"
Ensure-Path -PathToCheck $NewExePath -Label "Executavel novo"

$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$cycleDir = Join-Path "docs\coordination\cycles" $timestamp
New-Item -ItemType Directory -Path $cycleDir -Force | Out-Null

$comparisonFile = Join-Path $cycleDir "comparacao.md"
$delegationFile = Join-Path $cycleDir "delegacoes.md"

Start-Process -FilePath $LegacyExePath | Out-Null
Start-Sleep -Milliseconds 900
Start-Process -FilePath $NewExePath | Out-Null

@"
# Ciclo de Comparacao - $timestamp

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
- Pronto para nova iteracao: nao
"@ | Set-Content $comparisonFile

@"
# Delegacoes - ciclo $timestamp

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
"@ | Set-Content $delegationFile

Write-Host "Ciclo criado em: $cycleDir"
Write-Host "Comparacao: $comparisonFile"
Write-Host "Delegacoes: $delegationFile"
