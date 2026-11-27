namespace papers_please.src.Model
{
    /// <summary>
    /// Representa a classe de itens de pedidos de compra do sistema.
    /// </summary>
    public class PurchaseOrderItem
    {
        public int PurchaseOrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Subtotal { get; set; }
    }
}
