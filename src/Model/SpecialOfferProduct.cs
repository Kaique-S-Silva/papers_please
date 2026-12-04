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

        /// <summary>Nome do produto (somente leitura, vem da consulta; não é gravado).</summary>
        public string? ProductName { get; set; }

        /// <summary>Preço de venda atual do produto (somente leitura, vem da consulta; não é gravado).</summary>
        public decimal? ProductSalePrice { get; set; }

        /// <summary>Preço com o desconto da promoção (calculado, mesmo arredondamento da tela de venda).</summary>
        public decimal? PromotionalPrice =>
            ProductSalePrice == null
                ? null
                : ProductSalePrice.Value - Math.Round(ProductSalePrice.Value * DiscountPercentage / 100m, 2);
    }
}
