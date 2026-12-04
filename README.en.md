<div align="center">

<img src="src/FinFlow.Web/wwwroot/favicon.svg" width="76" alt="Yoppi FinFlow">

# Yoppi FinFlow

**An open-source financial ERP in .NET 10, built for real learning:** accounts payable and receivable, approval by
authority level, bank reconciliation, double-entry accounting, CNAB bank files, real-time chat and an AI assistant that
respects permissions.

[Português](README.md) · **English** · [Español](README.es.md)

[![CI](https://github.com/flp-tech-solutions/yoppi-finflow/actions/workflows/ci.yml/badge.svg)](https://github.com/flp-tech-solutions/yoppi-finflow/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1?logo=postgresql&logoColor=white)
![Tests](https://img.shields.io/badge/tests-119%20passing-2ea44f)
[![MIT License](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

<img src="docs/img/dashboard.png" alt="Yoppi FinFlow dashboard" width="860">

</div>

## Why this project

Most .NET samples stop at CRUD. FinFlow goes where a real finance system goes: money with business rules, approvals by
amount, banks that confirm later, statements that must match and books that must balance. All of it with tests, a real
database and the protections a business system needs. Study it, debug it, break it on purpose and evolve it.

| | |
|---|---|
| 🧾 **Payables and receivables** | installments, interest and late fees, partial payments, reversals, delinquency |
| ✅ **Approval by authority level** | configurable rules by amount: automatic, manager or director |
| 🏦 **Banks and CNAB** | simulated bank integrations (Banco do Brasil, Itaú, Santander) with webhooks and CNAB files |
| 🔁 **Reconciliation** | CSV statement import, automatic matching by amount and date, manual reconciliation |
| 📒 **Accounting** | chart of accounts, double-entry postings, trial balance, ledger and income statement |
| 🛒 **Purchasing and cash flow** | request, order and receipt; cash projection |
| 💬 **Real-time internal chat** | SignalR, mentions, pinned messages, isolated per company and per conversation |
| 🤖 **AI assistant (RAG)** | answers with sources, only from data the user may see; runs locally, no API key |
| 👥 **Multi-company and roles** | Admin, Finance, Manager, Director and Auditor, with an audit trail |

The interface and the business vocabulary are in Brazilian Portuguese (CNAB, PIX and Brazilian accounting are part of
the case).

## Getting started

### With Docker (app + PostgreSQL)

```bash
git clone https://github.com/flp-tech-solutions/yoppi-finflow.git
cd yoppi-finflow
./scripts/gerar-env.sh          # Windows: powershell scripts\gerar-env.ps1
docker compose up -d --build
```

Open **http://localhost:8080** and sign in as `admin@demo.com` with the password printed by `gerar-env` (stored in `.env`
as `DEMO_PASSWORD`). The database starts with migrations and sample data applied.

### For development (`dotnet run`)

```bash
docker compose -f docker-compose.dev.yml up -d   # PostgreSQL only, bound to 127.0.0.1
dotnet run --project src/FinFlow.Web              # http://localhost:5063 · study password: Senha123!
```

No Docker at all? `Database__Provider=InMemory dotnet run --project src/FinFlow.Web` runs fully in memory (data is lost
on restart).

### Demo users

| User | Role | Can |
|---|---|---|
| `admin@demo.com` | Admin | everything, including approval rules, jobs and API |
| `financeiro@demo.com` | Finance | create, post and pay |
| `gerente@demo.com` | Manager | approve up to R$ 10,000 |
| `diretor@demo.com` | Director | approve large amounts |
| `auditor@demo.com` | Auditor | view and audit only |

## Screens

| | |
|---|---|
| <img src="docs/img/contas.png" alt="Accounts payable list"> | <img src="docs/img/rag.png" alt="AI assistant answering with sources"> |
| <img src="docs/img/fluxo-caixa.png" alt="Cash flow"> | <img src="docs/img/dre.png" alt="Income statement from accounting entries"> |

## Security

It is a learning project, but it was reviewed like a business system:

- **No secrets in code.** Database password, webhook token and demo password come from `.env`, generated with random
  values. Outside development the app **refuses to start** without them.
- **Protected sign-in:** strong passwords, 15-minute lockout after 5 failures and per-IP rate limiting.
- **Antiforgery tokens** on every POST; `HttpOnly`, `SameSite` cookies, secure over HTTPS.
- **Security headers** (CSP, `X-Frame-Options`, `nosniff`, `Referrer-Policy`, `Permissions-Policy`).
- **Multi-company isolation** through an EF Core global filter, including the real-time chat; only participants receive
  a conversation's messages.
- **Bank webhook** with a mandatory token compared in constant time, plus rate limiting.
- **Attachments:** extension and size validated, content type decided by the server, always downloaded as attachment.
- **Swagger and the jobs dashboard** closed in production (Admin only on `/hangfire`).
- **Dependencies watched:** CI fails if any package has a known vulnerability.

Found a vulnerability? See [SECURITY.md](SECURITY.md).

## Architecture

```mermaid
flowchart LR
    Web["FinFlow.Web<br/>MVC · API /api/v1 · SignalR"] --> App["FinFlow.Application<br/>business rules"]
    App --> Infra["FinFlow.Infrastructure<br/>EF Core · fake banks · CNAB · RAG · jobs"]
    Infra --> Domain["FinFlow.Domain<br/>entities · enums · roles"]
    App --> Domain
    Infra --> PG[("PostgreSQL")]
```

## Tests

```bash
dotnet test tests/FinFlow.Tests.Unit           # 95 business-rule tests
dotnet test tests/FinFlow.Tests.Integration    # 24 tests with the real app and PostgreSQL (Testcontainers)
```

Integration tests start a throwaway PostgreSQL with Docker. To use an existing one, set `FINFLOW_TEST_PG` to the
connection string of an empty database. CI also runs browser tests (Playwright) and the full `docker compose`.

## Learn more

The **[Guide](docs/GUIA.md)** (in Portuguese) explains what an ERP is, the full expense and revenue cycles,
reconciliation, chart of accounts, double-entry bookkeeping, the implemented business rules and where to set breakpoints
for each flow.

> **Note:** this is a learning project. Banks, CNAB, e-mail, WhatsApp and the AI provider are **simulated**. Do not use
> it to move real money.

## License

[MIT](LICENSE) © [Yoppi](https://yoppi.com.br). An open project by Yoppi, like
[yoppi-scanner](https://github.com/flp-tech-solutions/yoppi-scanner).
