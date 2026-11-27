namespace papers_please.src.Model
{
    /// <summary>
    /// Representa a classe de inventário do sistema.
    /// </summary>
    public class Inventory
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 0;
        public int MinStock { get; set; } = 5;
        public string? Location { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
}
