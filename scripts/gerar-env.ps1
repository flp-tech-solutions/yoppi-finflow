# Cria o .env com segredos aleatorios (nao sobrescreve um .env existente).
$root = Split-Path -Parent $PSScriptRoot
$envFile = Join-Path $root '.env'
if (Test-Path $envFile) { Write-Host '.env ja existe; apague-o se quiser gerar de novo.'; exit 1 }
function New-Random([int]$n) {
  $chars = [char[]]'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789'
  $bytes = [System.Security.Cryptography.RandomNumberGenerator]::GetBytes($n)
  -join ($bytes | ForEach-Object { $chars[$_ % $chars.Length] })
}
$demo = "Demo-$(New-Random 10)#9"
@"
POSTGRES_PASSWORD=$(New-Random 32)
BANK_WEBHOOK_TOKEN=$(New-Random 40)
DEMO_PASSWORD=$demo
APP_PORT=8080
"@ | Set-Content -Path $envFile -Encoding utf8NoBOM
Write-Host ".env criado. Usuario: admin@demo.com - senha: $demo"
