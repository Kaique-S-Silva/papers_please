namespace papers_please.src.Model
{
    /// <summary>
    /// Representa a classe de fornecedores do sistema.
    /// </summary>
    public class Supplier
    {
        public int SupplierId { get; set; }
        public string LegalName { get; set; } = string.Empty;
        public string? TradeName { get; set; }
        public string CNPJ { get; set; } = string.Empty;

        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? ContactName { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
