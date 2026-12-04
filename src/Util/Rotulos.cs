using papers_please.src.Model;

namespace papers_please.src.Util
{
    /// <summary>Item de ComboBox: o valor (gravado no banco) e o texto mostrado ao usuário.</summary>
    public sealed record Opcao<T>(T Valor, string Texto);

    /// <summary>
    /// Textos em português dos valores que o banco guarda em inglês (ENUMs).
    /// As chaves são o nome do enum, que é exatamente o que vem do banco.
    /// </summary>
    public static class Rotulos
    {
        public static readonly IReadOnlyDictionary<string, string> FormaPagamento = new Dictionary<string, string>
        {
            [nameof(PaymentMethod.CASH)] = "Dinheiro",
            [nameof(PaymentMethod.PIX)] = "PIX",
            [nameof(PaymentMethod.DEBIT)] = "Débito",
            [nameof(PaymentMethod.CREDIT)] = "Crédito"
        };

        public static readonly IReadOnlyDictionary<string, string> StatusVenda = new Dictionary<string, string>
        {
            [nameof(SaleStatus.COMPLETED)] = "Concluída",
            [nameof(SaleStatus.CANCELED)] = "Cancelada"
        };

        public static readonly IReadOnlyDictionary<string, string> StatusPedido = new Dictionary<string, string>
        {
            [nameof(PurchaseOrderStatus.OPEN)] = "Em aberto",
            [nameof(PurchaseOrderStatus.RECEIVED)] = "Recebido",
            [nameof(PurchaseOrderStatus.CANCELED)] = "Cancelado"
        };

        public static readonly IReadOnlyDictionary<string, string> TipoMovimento = new Dictionary<string, string>
        {
            [nameof(InventoryMovementType.ENTRY)] = "Entrada",
            [nameof(InventoryMovementType.EXIT)] = "Saída"
        };

        public static readonly IReadOnlyDictionary<string, string> MotivoMovimento = new Dictionary<string, string>
        {
            [nameof(ReasonForMovement.SALE)] = "Venda",
            [nameof(ReasonForMovement.PURCHASE)] = "Compra",
            [nameof(ReasonForMovement.ADJUSTMENT)] = "Ajuste",
            [nameof(ReasonForMovement.LOSS)] = "Perda",
            [nameof(ReasonForMovement.RETURN)] = "Devolução"
        };

        /// <summary>Situação do estoque no relatório de posição (texto calculado no SQL).</summary>
        public static readonly IReadOnlyDictionary<string, string> SituacaoEstoque = new Dictionary<string, string>
        {
            ["BAIXO"] = "Baixo",
            ["OK"] = "OK"
        };

        /// <summary>
        /// Lista para ComboBox com os valores do enum e seus textos.
        /// Use com DisplayMember = "Texto" e ValueMember = "Valor".
        /// </summary>
        public static List<Opcao<T>> Opcoes<T>(IReadOnlyDictionary<string, string> textos, params T[] valores)
            where T : struct, Enum
        {
            var lista = valores.Length > 0 ? valores : Enum.GetValues<T>();
            return lista.Select(v => new Opcao<T>(v, textos[v.ToString()])).ToList();
        }
    }
}
