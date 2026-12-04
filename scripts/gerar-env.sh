#!/usr/bin/env sh
# Cria o .env com segredos aleatorios (nao sobrescreve um .env existente).
set -eu
cd "$(dirname "$0")/.."
if [ -f .env ]; then echo ".env ja existe; apague-o se quiser gerar de novo."; exit 1; fi
rand() { LC_ALL=C tr -dc 'A-Za-z0-9' < /dev/urandom | head -c "$1"; }
DEMO="Demo-$(rand 10)#9"
cat > .env <<EOT
POSTGRES_PASSWORD=$(rand 32)
BANK_WEBHOOK_TOKEN=$(rand 40)
DEMO_PASSWORD=$DEMO
APP_PORT=8080
EOT
echo ".env criado. Usuario: admin@demo.com · senha: $DEMO"
