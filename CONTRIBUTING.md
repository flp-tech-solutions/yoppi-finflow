# Contribuindo

[English below](#english)

Obrigado por ajudar! Boas primeiras contribuições:

- **Regras de negócio novas** (juros, impostos, novos tipos de pagamento) com teste em `tests/FinFlow.Tests.Unit`.
- **Adapters bancários em sandbox** implementando `IBankPaymentService`.
- **Traduções** da interface (hoje em português).
- **Remover `onclick` inline** das telas, para endurecer a política de segurança de conteúdo (CSP).

Antes do pull request:

```bash
dotnet test tests/FinFlow.Tests.Unit
dotnet test tests/FinFlow.Tests.Integration   # precisa de Docker (ou FINFLOW_TEST_PG)
```

Mudou o modelo de dados? Gere a migration do PostgreSQL:

```bash
dotnet tool restore
dotnet ef migrations add NomeDaMudanca -p src/FinFlow.Infrastructure -s src/FinFlow.Web -o Data/Migrations
```

Regras da casa: nenhum segredo, token ou dado pessoal real em código, testes ou capturas; todo POST com antiforgery;
toda consulta respeitando a empresa do usuário; mensagens da interface em português.

## English

Thanks for helping! Run the unit and integration tests before opening a pull request, never commit secrets or real
personal data, and keep every query scoped to the user's company.
