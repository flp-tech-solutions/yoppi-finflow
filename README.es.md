<div align="center">

<img src="src/FinFlow.Web/wwwroot/favicon.svg" width="76" alt="Yoppi FinFlow">

# Yoppi FinFlow

**ERP financiero de código abierto en .NET 10, hecho para aprender de verdad:** cuentas por pagar y por cobrar,
aprobación por nivel de autoridad, conciliación bancaria, contabilidad por partida doble, archivos bancarios CNAB, chat en
tiempo real y un asistente con IA que respeta los permisos.

[Português](README.md) · [English](README.en.md) · **Español**

[![CI](https://github.com/flp-tech-solutions/yoppi-finflow/actions/workflows/ci.yml/badge.svg)](https://github.com/flp-tech-solutions/yoppi-finflow/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1?logo=postgresql&logoColor=white)
![Pruebas](https://img.shields.io/badge/pruebas-119%20pasando-2ea44f)
[![Licencia MIT](https://img.shields.io/badge/licencia-MIT-blue)](LICENSE)

<img src="docs/img/dashboard.png" alt="Panel de Yoppi FinFlow" width="860">

</div>

## Por qué este proyecto

La mayoría de los ejemplos de .NET se quedan en un CRUD. FinFlow llega hasta donde llega un sistema financiero real:
dinero con reglas de negocio, aprobaciones por monto, bancos que confirman después, extractos que deben cuadrar y una
contabilidad que cierra. Todo con pruebas, base de datos real y las protecciones que necesita un sistema de empresa.

| | |
|---|---|
| 🧾 **Cuentas por pagar y por cobrar** | cuotas, intereses y multas, pagos parciales, reversiones, morosidad |
| ✅ **Aprobación por nivel** | reglas configurables por monto: automática, gerente o director |
| 🏦 **Bancos y CNAB** | integraciones bancarias simuladas con webhooks y archivos CNAB |
| 🔁 **Conciliación** | importación de extractos CSV, conciliación automática por monto y fecha, y manual |
| 📒 **Contabilidad** | plan de cuentas, asientos por partida doble, balance de comprobación, mayor y estado de resultados |
| 💬 **Chat interno en tiempo real** | SignalR, menciones, mensajes fijados, aislado por empresa y por conversación |
| 🤖 **Asistente con IA (RAG)** | responde con fuentes y solo con datos que el usuario puede ver; local, sin clave de API |
| 👥 **Multiempresa y perfiles** | Admin, Finanzas, Gerente, Director y Auditor, con registro de auditoría |

La interfaz y el vocabulario del negocio están en portugués de Brasil.

## Inicio rápido

```bash
git clone https://github.com/flp-tech-solutions/yoppi-finflow.git
cd yoppi-finflow
./scripts/gerar-env.sh          # Windows: powershell scripts\gerar-env.ps1
docker compose up -d --build
```

Abre **http://localhost:8080** e inicia sesión con `admin@demo.com` y la contraseña que muestra `gerar-env` (queda en
`.env`, como `DEMO_PASSWORD`).

Para desarrollar: `docker compose -f docker-compose.dev.yml up -d` y `dotnet run --project src/FinFlow.Web`
(http://localhost:5063, contraseña de estudio `Senha123!`). Sin Docker: `Database__Provider=InMemory`.

## Seguridad

- **Ningún secreto en el código:** todo viene del `.env`, generado con valores aleatorios; fuera de desarrollo la
  aplicación no arranca sin ellos.
- Inicio de sesión con contraseña fuerte, bloqueo tras 5 errores y límite de intentos por IP.
- Token antiforgery en todo POST, cookies `HttpOnly` y `SameSite`, cabeceras de seguridad (CSP y otras).
- Aislamiento multiempresa, también en el chat en tiempo real.
- Webhook bancario con token obligatorio comparado en tiempo constante.
- Adjuntos validados, con el tipo decidido por el servidor.
- El CI falla si algún paquete tiene una vulnerabilidad conocida.

## Pruebas

```bash
dotnet test tests/FinFlow.Tests.Unit           # 95 pruebas de reglas de negocio
dotnet test tests/FinFlow.Tests.Integration    # 24 pruebas con la app real y PostgreSQL
```

> **Aviso:** es un proyecto de estudio. Bancos, CNAB, e-mail, WhatsApp y el proveedor de IA son **simulados**.

## Licencia

[MIT](LICENSE) © [Yoppi](https://yoppi.com.br). Un proyecto abierto de Yoppi, como
[yoppi-scanner](https://github.com/flp-tech-solutions/yoppi-scanner).
