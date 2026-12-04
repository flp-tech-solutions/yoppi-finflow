<div align="center">

<img src="src/FinFlow.Web/wwwroot/favicon.svg" width="76" alt="Yoppi FinFlow">

# Yoppi FinFlow

**ERP financeiro open source em .NET 10 para estudar de verdade:** contas a pagar e a receber, aprovação por alçada,
conciliação bancária, contabilidade por partida dobrada, CNAB, chat em tempo real e um assistente com IA que respeita
permissões.

**Português** · [English](README.en.md) · [Español](README.es.md)

[![CI](https://github.com/flp-tech-solutions/yoppi-finflow/actions/workflows/ci.yml/badge.svg)](https://github.com/flp-tech-solutions/yoppi-finflow/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1?logo=postgresql&logoColor=white)
![Testes](https://img.shields.io/badge/testes-119%20passando-2ea44f)
[![Licença MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-blue)](LICENSE)

<img src="docs/img/dashboard.png" alt="Painel do Yoppi FinFlow com contas a pagar, vencidas, gráficos por categoria e centro de custo" width="860">

</div>

## Por que este projeto

A maioria dos exemplos de .NET para em um CRUD. O FinFlow vai até onde um sistema financeiro de verdade vai: dinheiro
com regra de negócio, aprovação por valor, banco que confirma depois, extrato que precisa bater e contabilidade que fecha.
Tudo com testes, banco de dados real e as proteções que um sistema de empresa precisa. Serve para estudar, debugar,
quebrar de propósito e evoluir.

| | |
|---|---|
| 🧾 **Contas a pagar e a receber** | parcelamento, juros e multa, baixa parcial, estorno, inadimplência |
| ✅ **Aprovação por alçada** | regras configuráveis por valor: automático, gerente ou diretor |
| 🏦 **Bancos e CNAB** | integrações bancárias simuladas (BB, Itaú, Santander) com webhook, remessa e retorno CNAB |
| 🔁 **Conciliação** | importação de extrato CSV, casamento automático por valor e data, conciliação manual |
| 📒 **Contabilidade** | plano de contas, lançamento por partida dobrada, balancete, razão e DRE automáticos |
| 🛒 **Compras e fluxo de caixa** | solicitação, pedido e recebimento; projeção de caixa |
| 💬 **Chat interno em tempo real** | SignalR, menções, mensagens fixadas, isolado por empresa e por conversa |
| 🤖 **Assistente com IA (RAG)** | responde com as fontes e só com dados que o usuário pode ver; roda local, sem chave de API |
| 👥 **Multiempresa e perfis** | Admin, Financeiro, Gerente, Diretor e Auditor, com trilha de auditoria |

## Começando

### Com Docker (app + PostgreSQL)

```bash
git clone https://github.com/flp-tech-solutions/yoppi-finflow.git
cd yoppi-finflow
./scripts/gerar-env.sh          # Windows: powershell scripts\gerar-env.ps1
docker compose up -d --build
```

Abra **http://localhost:8080** e entre com `admin@demo.com` e a senha mostrada pelo `gerar-env` (fica no `.env`, em
`DEMO_PASSWORD`). O banco sobe com as migrations e dados de exemplo.

### Para desenvolver (`dotnet run`)

```bash
docker compose -f docker-compose.dev.yml up -d   # só o PostgreSQL, preso em 127.0.0.1
dotnet run --project src/FinFlow.Web              # http://localhost:5063 · senha de estudo: Senha123!
```

Sem Docker nenhum? `Database__Provider=InMemory dotnet run --project src/FinFlow.Web` roda tudo em memória (os dados
somem ao reiniciar).

### Usuários de demonstração

| Usuário | Perfil | Pode |
|---|---|---|
| `admin@demo.com` | Admin | tudo, inclusive regras de aprovação, jobs e API |
| `financeiro@demo.com` | Financeiro | cadastrar, lançar e pagar |
| `gerente@demo.com` | Gerente | aprovar até R$ 10.000 |
| `diretor@demo.com` | Diretor | aprovar valores altos |
| `auditor@demo.com` | Auditor | só visualizar e auditar |

## Telas

| | |
|---|---|
| <img src="docs/img/contas.png" alt="Lista de contas a pagar com filtros"> | <img src="docs/img/rag.png" alt="Assistente com IA respondendo com fontes"> |
| <img src="docs/img/fluxo-caixa.png" alt="Fluxo de caixa"> | <img src="docs/img/dre.png" alt="DRE gerada pelos lançamentos contábeis"> |

<p align="center"><img src="docs/img/mobile.png" alt="Painel no celular" width="260"></p>

## Segurança

O projeto é didático, mas foi revisado como um sistema de empresa:

- **Nenhum segredo no código.** Senhas do banco, token do webhook e senha de demonstração vêm do `.env`, gerado com
  valores aleatórios. Fora do ambiente de desenvolvimento o app **não sobe** sem eles.
- **Login protegido:** senha forte, bloqueio após 5 erros por 15 minutos e limite de tentativas por IP.
- **Formulários com token antiforgery** em todo POST, cookies `HttpOnly` e `SameSite`, seguros em HTTPS.
- **Cabeçalhos de segurança** (CSP, `X-Frame-Options`, `nosniff`, `Referrer-Policy`, `Permissions-Policy`).
- **Isolamento multiempresa** por filtro global no EF Core, inclusive no chat em tempo real; só quem participa de uma
  conversa recebe as mensagens dela.
- **Webhook do banco** com token obrigatório comparado em tempo constante e limite de requisições.
- **Anexos:** extensão e tamanho validados, tipo do arquivo decidido pelo servidor, download sempre como anexo.
- **Swagger e painel de jobs** fechados em produção (só Admin no `/hangfire`).
- **Dependências vigiadas:** o CI falha se algum pacote tiver vulnerabilidade conhecida.

Achou uma falha? Veja o [SECURITY.md](SECURITY.md).

## Arquitetura

```mermaid
flowchart LR
    Web["FinFlow.Web<br/>MVC · API /api/v1 · SignalR"] --> App["FinFlow.Application<br/>regras de negócio"]
    App --> Infra["FinFlow.Infrastructure<br/>EF Core · bancos fake · CNAB · RAG · jobs"]
    Infra --> Domain["FinFlow.Domain<br/>entidades · enums · perfis"]
    App --> Domain
    Infra --> PG[("PostgreSQL")]
```

## Testes

```bash
dotnet test tests/FinFlow.Tests.Unit           # 95 testes de regra de negócio
dotnet test tests/FinFlow.Tests.Integration    # 24 testes com o app real e PostgreSQL (Testcontainers)
```

Os testes de integração sobem um PostgreSQL descartável com Docker. Para usar um banco já existente, defina
`FINFLOW_TEST_PG` com a connection string de um banco vazio. O CI ainda roda testes no navegador (Playwright) e o
`docker compose` completo.

## Para estudar

O **[Guia](docs/GUIA.md)** explica o que é um ERP, os ciclos de despesa e receita do início ao fim, conciliação, plano de
contas, partida dobrada, as regras de negócio implementadas e onde colocar o breakpoint em cada fluxo. Também traz
exercícios para quebrar e consertar.

> **Aviso:** é um projeto de estudo. Bancos, CNAB, e-mail, WhatsApp e o provedor de IA são **simulados**. Não use para
> movimentar dinheiro de verdade.

## Contribuindo

Pull requests são bem-vindos: veja o [CONTRIBUTING.md](CONTRIBUTING.md).

## Licença

[MIT](LICENSE) © [Yoppi](https://yoppi.com.br). Um projeto aberto da Yoppi, como o
[yoppi-scanner](https://github.com/flp-tech-solutions/yoppi-scanner).
