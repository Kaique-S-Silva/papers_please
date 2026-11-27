namespace papers_please.src.Model
{
    /// <summary>
    /// Representa a classe de ofertas especiais do sistema.
    /// </summary>
    public class SpecialOffer
    {
        public int SpecialOfferId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
