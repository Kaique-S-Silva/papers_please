namespace papers_please.src.Model
{
    public enum PurchaseOrderStatus
    {
        OPEN,
        RECEIVED,
        CANCELED
    }
    /// <summary>
    /// Representa a classe de pedidos de compra do sistema.
    /// </summary>
    public class PurchaseOrder
    {
        public int PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public DateTime? ReceiveDate { get; set; }
        public decimal TotalValue { get; set; } = 0;
        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.OPEN;
        public string? Observation { get; set; }
    }
}
