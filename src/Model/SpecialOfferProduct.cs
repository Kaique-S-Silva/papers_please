namespace papers_please.src.Model
{
    /// <summary>
    /// Representa a classe de produtos com ofertas especiais do sistema.
    /// </summary>
    public class SpecialOfferProduct
    {
        public int SpecialOfferId { get; set; }
        public int ProductId { get; set; }
        public decimal DiscountPercentage { get; set; } = 0;
    }
}
