namespace papers_please.src.Model
{
    public enum InventoryMovementType
    {
        ENTRY,
        EXIT
    }
    public enum ReasonForMovement
    {
        PURCHASE,
        SALE,
        ADJUSTMENT,
        LOSS,
        RETURN
    }
    /// <summary>
    /// Representa a classe de movimentação de inventário do sistema.
    /// </summary>
    public class InventoryMovement
    {
        public int InventoryMovementId { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public InventoryMovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public ReasonForMovement Reason { get; set; }
        public int? SaleId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string? Observation { get; set; }
        public DateTime MovementDate { get; set; }
    }
}
