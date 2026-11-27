namespace papers_please.src.Model
{
    public enum PaymentMethod
    {
        CASH,
        PIX,
        DEBIT,
        CREDIT
    }

    public enum SaleStatus
    {
        COMPLETED,
        CANCELED
    }
    /// <summary>
    /// Representa a classe de vendas do sistema.
    /// </summary>
    public class Sale
    {
        public int SaleId { get; set; }
        public int? CustomerId { get; set; }
        public int UserId { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal Subtotal { get; set; } = 0;
        public decimal Discount { get; set; } = 0;
        public decimal TotalValue {  get; set; } = 0;
        public PaymentMethod PaymentMethod { get; set; }
        public SaleStatus Status { get; set; } = SaleStatus.COMPLETED;

    }
}
