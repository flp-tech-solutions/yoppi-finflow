using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FinFlow.Data.Migrations
{
    /// <inheritdoc />
    public partial class InicialPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    NomeCompleto = table.Column<string>(type: "text", nullable: false),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AUDIT_LOGS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Usuario = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    DataHora = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Acao = table.Column<int>(type: "integer", nullable: false),
                    Entidade = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    EntidadeId = table.Column<int>(type: "integer", nullable: false),
                    Campo = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    ValorAnterior = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ValorNovo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Ip = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Motivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AUDIT_LOGS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BANK_WEBHOOK_EVENTS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CodigoTransacao = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    StatusInformado = table.Column<int>(type: "integer", nullable: false),
                    Payload = table.Column<string>(type: "text", nullable: true),
                    RecebidoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Processado = table.Column<bool>(type: "boolean", nullable: false),
                    Resultado = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BANK_WEBHOOK_EVENTS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CentrosCusto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CentrosCusto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    RazaoSocial = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NomeFantasia = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    TipoDocumento = table.Column<int>(type: "integer", nullable: false),
                    Documento = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Endereco = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CONTAS_CONTABEIS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    Natureza = table.Column<int>(type: "integer", nullable: false),
                    Analitica = table.Column<bool>(type: "boolean", nullable: false),
                    Ativa = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTAS_CONTABEIS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContasBancarias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Banco = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    BancoIntegracao = table.Column<int>(type: "integer", nullable: false),
                    Agencia = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Conta = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    TipoConta = table.Column<int>(type: "integer", nullable: false),
                    SaldoInicial = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContasBancarias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EMPRESAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RazaoSocial = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Cnpj = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    Ativa = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMPRESAS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FORNECEDORES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    RazaoSocial = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NomeFantasia = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    TipoDocumento = table.Column<int>(type: "integer", nullable: false),
                    Documento = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Endereco = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Banco = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Agencia = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Conta = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    TipoConta = table.Column<int>(type: "integer", nullable: true),
                    ChavePix = table.Column<string>(type: "character varying(140)", maxLength: 140, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FORNECEDORES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LANCAMENTOS_CONTABEIS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Data = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Historico = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Origem = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LANCAMENTOS_CONTABEIS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NOTIFICACOES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Destinatario = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Titulo = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Mensagem = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Link = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Severidade = table.Column<int>(type: "integer", nullable: false),
                    Lida = table.Column<bool>(type: "boolean", nullable: false),
                    LidaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NOTIFICACOES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CONTAS_RECEBER",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    CategoriaId = table.Column<int>(type: "integer", nullable: true),
                    Valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorRecebido = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DataEmissao = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataVencimento = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataRecebimento = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    FormaRecebimento = table.Column<int>(type: "integer", nullable: false),
                    Observacao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTAS_RECEBER", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CONTAS_RECEBER_CLIENTES_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "CLIENTES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CONTAS_RECEBER_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CONTAS_PAGAR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    FornecedorId = table.Column<int>(type: "integer", nullable: false),
                    CategoriaId = table.Column<int>(type: "integer", nullable: false),
                    CentroCustoId = table.Column<int>(type: "integer", nullable: false),
                    ValorOriginal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorLiquido = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorPago = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DataEmissao = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataCompetencia = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataVencimento = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    FormaPagamento = table.Column<int>(type: "integer", nullable: false),
                    CodigoBarras = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    ChavePix = table.Column<string>(type: "character varying(140)", maxLength: 140, nullable: true),
                    Observacao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ContaOrigemId = table.Column<int>(type: "integer", nullable: true),
                    NumeroParcela = table.Column<int>(type: "integer", nullable: false),
                    TotalParcelas = table.Column<int>(type: "integer", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTAS_PAGAR", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CONTAS_PAGAR_CONTAS_PAGAR_ContaOrigemId",
                        column: x => x.ContaOrigemId,
                        principalTable: "CONTAS_PAGAR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CONTAS_PAGAR_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CONTAS_PAGAR_CentrosCusto_CentroCustoId",
                        column: x => x.CentroCustoId,
                        principalTable: "CentrosCusto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CONTAS_PAGAR_FORNECEDORES_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "FORNECEDORES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "REGRAS_APROVACAO",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Ativa = table.Column<bool>(type: "boolean", nullable: false),
                    ValorMinimo = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorMaximo = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    CategoriaId = table.Column<int>(type: "integer", nullable: true),
                    CentroCustoId = table.Column<int>(type: "integer", nullable: true),
                    FornecedorId = table.Column<int>(type: "integer", nullable: true),
                    NivelExigido = table.Column<int>(type: "integer", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REGRAS_APROVACAO", x => x.Id);
                    table.ForeignKey(
                        name: "FK_REGRAS_APROVACAO_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_REGRAS_APROVACAO_CentrosCusto_CentroCustoId",
                        column: x => x.CentroCustoId,
                        principalTable: "CentrosCusto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_REGRAS_APROVACAO_FORNECEDORES_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "FORNECEDORES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PARTIDAS_CONTABEIS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LancamentoContabilId = table.Column<int>(type: "integer", nullable: false),
                    ContaContabilId = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PARTIDAS_CONTABEIS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PARTIDAS_CONTABEIS_CONTAS_CONTABEIS_ContaContabilId",
                        column: x => x.ContaContabilId,
                        principalTable: "CONTAS_CONTABEIS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PARTIDAS_CONTABEIS_LANCAMENTOS_CONTABEIS_LancamentoContabil~",
                        column: x => x.LancamentoContabilId,
                        principalTable: "LANCAMENTOS_CONTABEIS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RECEBIMENTOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContaReceberId = table.Column<int>(type: "integer", nullable: false),
                    DataRecebimento = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ValorRecebido = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ContaBancariaId = table.Column<int>(type: "integer", nullable: true),
                    FormaRecebimento = table.Column<int>(type: "integer", nullable: false),
                    Observacao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RECEBIMENTOS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RECEBIMENTOS_CONTAS_RECEBER_ContaReceberId",
                        column: x => x.ContaReceberId,
                        principalTable: "CONTAS_RECEBER",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RECEBIMENTOS_ContasBancarias_ContaBancariaId",
                        column: x => x.ContaBancariaId,
                        principalTable: "ContasBancarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ANEXOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContaPagarId = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    NomeArquivo = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CaminhoRelativo = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Tamanho = table.Column<long>(type: "bigint", nullable: false),
                    EnviadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ANEXOS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ANEXOS_CONTAS_PAGAR_ContaPagarId",
                        column: x => x.ContaPagarId,
                        principalTable: "CONTAS_PAGAR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "APROVACOES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContaPagarId = table.Column<int>(type: "integer", nullable: false),
                    NivelExigido = table.Column<int>(type: "integer", nullable: false),
                    Resultado = table.Column<int>(type: "integer", nullable: false),
                    Aprovador = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    DataDecisao = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Observacao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APROVACOES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_APROVACOES_CONTAS_PAGAR_ContaPagarId",
                        column: x => x.ContaPagarId,
                        principalTable: "CONTAS_PAGAR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BAIXAS_PAGAMENTO",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContaPagarId = table.Column<int>(type: "integer", nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ValorPago = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Encargos = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ContaBancariaId = table.Column<int>(type: "integer", nullable: true),
                    FormaPagamento = table.Column<int>(type: "integer", nullable: false),
                    Comprovante = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Observacao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Justificativa = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BAIXAS_PAGAMENTO", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BAIXAS_PAGAMENTO_CONTAS_PAGAR_ContaPagarId",
                        column: x => x.ContaPagarId,
                        principalTable: "CONTAS_PAGAR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BAIXAS_PAGAMENTO_ContasBancarias_ContaBancariaId",
                        column: x => x.ContaBancariaId,
                        principalTable: "ContasBancarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BANK_TRANSACTIONS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContaPagarId = table.Column<int>(type: "integer", nullable: false),
                    Banco = table.Column<int>(type: "integer", nullable: false),
                    TipoPagamento = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CodigoTransacao = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    Valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PayloadEnvio = table.Column<string>(type: "text", nullable: true),
                    PayloadResposta = table.Column<string>(type: "text", nullable: true),
                    DataEnvio = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataRetorno = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MensagemErro = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    StatusConciliacao = table.Column<int>(type: "integer", nullable: false),
                    DataConciliacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BANK_TRANSACTIONS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BANK_TRANSACTIONS_CONTAS_PAGAR_ContaPagarId",
                        column: x => x.ContaPagarId,
                        principalTable: "CONTAS_PAGAR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EXTRATO_BANCARIO",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Data = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Documento = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    Banco = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Tipo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    DataConciliacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ContaPagarId = table.Column<int>(type: "integer", nullable: true),
                    ContaReceberId = table.Column<int>(type: "integer", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EXTRATO_BANCARIO", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EXTRATO_BANCARIO_CONTAS_PAGAR_ContaPagarId",
                        column: x => x.ContaPagarId,
                        principalTable: "CONTAS_PAGAR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_EXTRATO_BANCARIO_CONTAS_RECEBER_ContaReceberId",
                        column: x => x.ContaReceberId,
                        principalTable: "CONTAS_RECEBER",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RETENCOES_IMPOSTO",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContaPagarId = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    Aliquota = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RETENCOES_IMPOSTO", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RETENCOES_IMPOSTO_CONTAS_PAGAR_ContaPagarId",
                        column: x => x.ContaPagarId,
                        principalTable: "CONTAS_PAGAR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SOLICITACOES_COMPRA",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    FornecedorId = table.Column<int>(type: "integer", nullable: false),
                    CategoriaId = table.Column<int>(type: "integer", nullable: false),
                    CentroCustoId = table.Column<int>(type: "integer", nullable: false),
                    ValorEstimado = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Justificativa = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    SolicitadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    DataRecebimento = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ContaPagarGeradaId = table.Column<int>(type: "integer", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SOLICITACOES_COMPRA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SOLICITACOES_COMPRA_CONTAS_PAGAR_ContaPagarGeradaId",
                        column: x => x.ContaPagarGeradaId,
                        principalTable: "CONTAS_PAGAR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_SOLICITACOES_COMPRA_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SOLICITACOES_COMPRA_CentrosCusto_CentroCustoId",
                        column: x => x.CentroCustoId,
                        principalTable: "CentrosCusto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SOLICITACOES_COMPRA_FORNECEDORES_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "FORNECEDORES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHAT_CONVERSAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    Area = table.Column<int>(type: "integer", nullable: true),
                    ContaPagarId = table.Column<int>(type: "integer", nullable: true),
                    FornecedorId = table.Column<int>(type: "integer", nullable: true),
                    SolicitacaoCompraId = table.Column<int>(type: "integer", nullable: true),
                    AnexoId = table.Column<int>(type: "integer", nullable: true),
                    CriadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHAT_CONVERSAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CHAT_CONVERSAS_CONTAS_PAGAR_ContaPagarId",
                        column: x => x.ContaPagarId,
                        principalTable: "CONTAS_PAGAR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CHAT_CONVERSAS_FORNECEDORES_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "FORNECEDORES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CHAT_CONVERSAS_SOLICITACOES_COMPRA_SolicitacaoCompraId",
                        column: x => x.SolicitacaoCompraId,
                        principalTable: "SOLICITACOES_COMPRA",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CHAT_MENSAGENS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ConversationId = table.Column<int>(type: "integer", nullable: false),
                    Autor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    AutorArea = table.Column<int>(type: "integer", nullable: false),
                    Texto = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Fixada = table.Column<bool>(type: "boolean", nullable: false),
                    Excluida = table.Column<bool>(type: "boolean", nullable: false),
                    VinculadaPagamento = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHAT_MENSAGENS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CHAT_MENSAGENS_CHAT_CONVERSAS_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "CHAT_CONVERSAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CHAT_PARTICIPANTES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ConversationId = table.Column<int>(type: "integer", nullable: false),
                    Usuario = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Area = table.Column<int>(type: "integer", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHAT_PARTICIPANTES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CHAT_PARTICIPANTES_CHAT_CONVERSAS_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "CHAT_CONVERSAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CHAT_ANEXOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MessageId = table.Column<int>(type: "integer", nullable: false),
                    NomeArquivo = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CaminhoRelativo = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Tamanho = table.Column<long>(type: "bigint", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHAT_ANEXOS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CHAT_ANEXOS_CHAT_MENSAGENS_MessageId",
                        column: x => x.MessageId,
                        principalTable: "CHAT_MENSAGENS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CHAT_LEITURAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MessageId = table.Column<int>(type: "integer", nullable: false),
                    Usuario = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    LidaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHAT_LEITURAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CHAT_LEITURAS_CHAT_MENSAGENS_MessageId",
                        column: x => x.MessageId,
                        principalTable: "CHAT_MENSAGENS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CHAT_MENCOES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MessageId = table.Column<int>(type: "integer", nullable: false),
                    UsuarioMencionado = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHAT_MENCOES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CHAT_MENCOES_CHAT_MENSAGENS_MessageId",
                        column: x => x.MessageId,
                        principalTable: "CHAT_MENSAGENS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ANEXOS_ContaPagarId",
                table: "ANEXOS",
                column: "ContaPagarId");

            migrationBuilder.CreateIndex(
                name: "IX_APROVACOES_ContaPagarId",
                table: "APROVACOES",
                column: "ContaPagarId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AUDIT_LOGS_Entidade_EntidadeId",
                table: "AUDIT_LOGS",
                columns: new[] { "Entidade", "EntidadeId" });

            migrationBuilder.CreateIndex(
                name: "IX_BAIXAS_PAGAMENTO_ContaBancariaId",
                table: "BAIXAS_PAGAMENTO",
                column: "ContaBancariaId");

            migrationBuilder.CreateIndex(
                name: "IX_BAIXAS_PAGAMENTO_ContaPagarId",
                table: "BAIXAS_PAGAMENTO",
                column: "ContaPagarId");

            migrationBuilder.CreateIndex(
                name: "IX_BANK_TRANSACTIONS_ContaPagarId",
                table: "BANK_TRANSACTIONS",
                column: "ContaPagarId");

            migrationBuilder.CreateIndex(
                name: "IX_BANK_WEBHOOK_EVENTS_CodigoTransacao",
                table: "BANK_WEBHOOK_EVENTS",
                column: "CodigoTransacao");

            migrationBuilder.CreateIndex(
                name: "IX_CHAT_ANEXOS_MessageId",
                table: "CHAT_ANEXOS",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_CHAT_CONVERSAS_ContaPagarId",
                table: "CHAT_CONVERSAS",
                column: "ContaPagarId");

            migrationBuilder.CreateIndex(
                name: "IX_CHAT_CONVERSAS_FornecedorId",
                table: "CHAT_CONVERSAS",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_CHAT_CONVERSAS_SolicitacaoCompraId",
                table: "CHAT_CONVERSAS",
                column: "SolicitacaoCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_CHAT_LEITURAS_MessageId_Usuario",
                table: "CHAT_LEITURAS",
                columns: new[] { "MessageId", "Usuario" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CHAT_MENCOES_MessageId",
                table: "CHAT_MENCOES",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_CHAT_MENSAGENS_ConversationId",
                table: "CHAT_MENSAGENS",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_CHAT_PARTICIPANTES_ConversationId_Usuario",
                table: "CHAT_PARTICIPANTES",
                columns: new[] { "ConversationId", "Usuario" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTES_Documento",
                table: "CLIENTES",
                column: "Documento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_CONTABEIS_EmpresaId_Codigo",
                table: "CONTAS_CONTABEIS",
                columns: new[] { "EmpresaId", "Codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_PAGAR_CategoriaId",
                table: "CONTAS_PAGAR",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_PAGAR_CentroCustoId",
                table: "CONTAS_PAGAR",
                column: "CentroCustoId");

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_PAGAR_ContaOrigemId",
                table: "CONTAS_PAGAR",
                column: "ContaOrigemId");

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_PAGAR_DataVencimento",
                table: "CONTAS_PAGAR",
                column: "DataVencimento");

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_PAGAR_FornecedorId",
                table: "CONTAS_PAGAR",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_PAGAR_Status",
                table: "CONTAS_PAGAR",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_RECEBER_CategoriaId",
                table: "CONTAS_RECEBER",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_RECEBER_ClienteId",
                table: "CONTAS_RECEBER",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_RECEBER_DataVencimento",
                table: "CONTAS_RECEBER",
                column: "DataVencimento");

            migrationBuilder.CreateIndex(
                name: "IX_CONTAS_RECEBER_Status",
                table: "CONTAS_RECEBER",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_EXTRATO_BANCARIO_ContaPagarId",
                table: "EXTRATO_BANCARIO",
                column: "ContaPagarId");

            migrationBuilder.CreateIndex(
                name: "IX_EXTRATO_BANCARIO_ContaReceberId",
                table: "EXTRATO_BANCARIO",
                column: "ContaReceberId");

            migrationBuilder.CreateIndex(
                name: "IX_FORNECEDORES_Documento",
                table: "FORNECEDORES",
                column: "Documento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LANCAMENTOS_CONTABEIS_Data",
                table: "LANCAMENTOS_CONTABEIS",
                column: "Data");

            migrationBuilder.CreateIndex(
                name: "IX_NOTIFICACOES_Destinatario_Lida",
                table: "NOTIFICACOES",
                columns: new[] { "Destinatario", "Lida" });

            migrationBuilder.CreateIndex(
                name: "IX_PARTIDAS_CONTABEIS_ContaContabilId",
                table: "PARTIDAS_CONTABEIS",
                column: "ContaContabilId");

            migrationBuilder.CreateIndex(
                name: "IX_PARTIDAS_CONTABEIS_LancamentoContabilId",
                table: "PARTIDAS_CONTABEIS",
                column: "LancamentoContabilId");

            migrationBuilder.CreateIndex(
                name: "IX_RECEBIMENTOS_ContaBancariaId",
                table: "RECEBIMENTOS",
                column: "ContaBancariaId");

            migrationBuilder.CreateIndex(
                name: "IX_RECEBIMENTOS_ContaReceberId",
                table: "RECEBIMENTOS",
                column: "ContaReceberId");

            migrationBuilder.CreateIndex(
                name: "IX_REGRAS_APROVACAO_CategoriaId",
                table: "REGRAS_APROVACAO",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_REGRAS_APROVACAO_CentroCustoId",
                table: "REGRAS_APROVACAO",
                column: "CentroCustoId");

            migrationBuilder.CreateIndex(
                name: "IX_REGRAS_APROVACAO_FornecedorId",
                table: "REGRAS_APROVACAO",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_RETENCOES_IMPOSTO_ContaPagarId",
                table: "RETENCOES_IMPOSTO",
                column: "ContaPagarId");

            migrationBuilder.CreateIndex(
                name: "IX_SOLICITACOES_COMPRA_CategoriaId",
                table: "SOLICITACOES_COMPRA",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_SOLICITACOES_COMPRA_CentroCustoId",
                table: "SOLICITACOES_COMPRA",
                column: "CentroCustoId");

            migrationBuilder.CreateIndex(
                name: "IX_SOLICITACOES_COMPRA_ContaPagarGeradaId",
                table: "SOLICITACOES_COMPRA",
                column: "ContaPagarGeradaId");

            migrationBuilder.CreateIndex(
                name: "IX_SOLICITACOES_COMPRA_FornecedorId",
                table: "SOLICITACOES_COMPRA",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_SOLICITACOES_COMPRA_Status",
                table: "SOLICITACOES_COMPRA",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ANEXOS");

            migrationBuilder.DropTable(
                name: "APROVACOES");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AUDIT_LOGS");

            migrationBuilder.DropTable(
                name: "BAIXAS_PAGAMENTO");

            migrationBuilder.DropTable(
                name: "BANK_TRANSACTIONS");

            migrationBuilder.DropTable(
                name: "BANK_WEBHOOK_EVENTS");

            migrationBuilder.DropTable(
                name: "CHAT_ANEXOS");

            migrationBuilder.DropTable(
                name: "CHAT_LEITURAS");

            migrationBuilder.DropTable(
                name: "CHAT_MENCOES");

            migrationBuilder.DropTable(
                name: "CHAT_PARTICIPANTES");

            migrationBuilder.DropTable(
                name: "EMPRESAS");

            migrationBuilder.DropTable(
                name: "EXTRATO_BANCARIO");

            migrationBuilder.DropTable(
                name: "NOTIFICACOES");

            migrationBuilder.DropTable(
                name: "PARTIDAS_CONTABEIS");

            migrationBuilder.DropTable(
                name: "RECEBIMENTOS");

            migrationBuilder.DropTable(
                name: "REGRAS_APROVACAO");

            migrationBuilder.DropTable(
                name: "RETENCOES_IMPOSTO");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "CHAT_MENSAGENS");

            migrationBuilder.DropTable(
                name: "CONTAS_CONTABEIS");

            migrationBuilder.DropTable(
                name: "LANCAMENTOS_CONTABEIS");

            migrationBuilder.DropTable(
                name: "CONTAS_RECEBER");

            migrationBuilder.DropTable(
                name: "ContasBancarias");

            migrationBuilder.DropTable(
                name: "CHAT_CONVERSAS");

            migrationBuilder.DropTable(
                name: "CLIENTES");

            migrationBuilder.DropTable(
                name: "SOLICITACOES_COMPRA");

            migrationBuilder.DropTable(
                name: "CONTAS_PAGAR");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "CentrosCusto");

            migrationBuilder.DropTable(
                name: "FORNECEDORES");
        }
    }
}
