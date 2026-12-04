using FinFlow.Domain.Enums;

namespace FinFlow.Helpers;

/// <summary>Mapeia status para classes Bootstrap (badges) - usado nas views.</summary>
public static class UiHelpers
{
    public static string BadgeConta(StatusConta status) => status switch
    {
        StatusConta.Paga => "bg-success",
        StatusConta.ParcialmentePaga => "bg-info text-dark",
        StatusConta.Vencida => "bg-danger",
        StatusConta.Pendente => "bg-secondary",
        StatusConta.EmAprovacao => "bg-warning text-dark",
        StatusConta.Aprovada or StatusConta.LiberadaParaPagamento => "bg-primary",
        StatusConta.Reprovada => "bg-danger",
        StatusConta.Cancelada => "bg-dark",
        StatusConta.Estornada => "bg-dark",
        StatusConta.Rascunho => "bg-light text-dark",
        _ => "bg-secondary"
    };

    public static string BadgeReceber(StatusReceber status) => status switch
    {
        StatusReceber.Recebida => "bg-success",
        StatusReceber.ParcialmenteRecebida => "bg-info text-dark",
        StatusReceber.Aberta => "bg-secondary",
        StatusReceber.Vencida => "bg-danger",
        StatusReceber.Cancelada => "bg-dark",
        _ => "bg-secondary"
    };

    public static string BadgeCompra(StatusCompra status) => status switch
    {
        StatusCompra.Recebida => "bg-success",
        StatusCompra.Aprovada => "bg-primary",
        StatusCompra.PedidoEmitido => "bg-info text-dark",
        StatusCompra.Solicitada => "bg-secondary",
        StatusCompra.Reprovada => "bg-danger",
        StatusCompra.Cancelada => "bg-dark",
        _ => "bg-secondary"
    };

    public static string BadgeConciliacao(StatusConciliacao status) => status switch
    {
        StatusConciliacao.Conciliado => "bg-success",
        StatusConciliacao.Divergente => "bg-warning text-dark",
        _ => "bg-secondary"
    };

    public static string BadgeTransacao(StatusTransacaoBancaria status) => status switch
    {
        StatusTransacaoBancaria.Sucesso => "bg-success",
        StatusTransacaoBancaria.Pendente => "bg-warning text-dark",
        StatusTransacaoBancaria.Erro => "bg-danger",
        _ => "bg-secondary"
    };

    // Palavras dos enums escritas sem acento no codigo e o jeito certo de mostrar na tela.
    private static readonly Dictionary<string, string> Acentos = new(StringComparer.OrdinalIgnoreCase)
    {
        ["aprovacao"] = "aprovação", ["conciliacao"] = "conciliação", ["edicao"] = "edição", ["exclusao"] = "exclusão",
        ["criacao"] = "criação", ["alteracao"] = "alteração", ["transferencia"] = "transferência", ["cartao"] = "cartão",
        ["credito"] = "crédito", ["debito"] = "débito", ["liquido"] = "líquido", ["divergencia"] = "divergência",
        ["operacoes"] = "operações", ["analise"] = "análise", ["nao"] = "não", ["receita"] = "receita",
        ["pix"] = "PIX", ["ted"] = "TED", ["doc"] = "DOC", ["cnab"] = "CNAB", ["ti"] = "TI",
    };

    /// <summary>Mostra um enum como texto: LiberadaParaPagamento vira "Liberada para pagamento".</summary>
    public static string Rotulo(Enum valor)
    {
        var palavras = System.Text.RegularExpressions.Regex.Matches(valor.ToString(), "[A-Z]{2,}(?=[A-Z][a-z]|$)|[A-Z]?[a-z0-9]+|[A-Z]+")
            .Select((m, i) =>
            {
                var w = Acentos.TryGetValue(m.Value, out var a) ? a : m.Value.ToLowerInvariant();
                return i == 0 && w.Length > 0 && char.IsLower(w[0]) ? char.ToUpperInvariant(w[0]) + w[1..] : w;
            });
        return string.Join(' ', palavras);
    }
}
