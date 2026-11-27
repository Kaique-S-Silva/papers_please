namespace papers_please.src.Model
{
    /// <summary>
    /// Representa a classe de itens de vendas do sistema.
    /// </summary>
    public class SaleItem
    {
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } = 0;
        public decimal Discount { get; set; } = 0;
        public decimal Subtotal { get; set; } = 0;
    }
}
