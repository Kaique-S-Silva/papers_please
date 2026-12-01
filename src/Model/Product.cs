namespace papers_please.src.Model
{
    /// <summary>
    /// Representa a classe de produtos do sistema.
    /// </summary>
    public class Product
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string? BarCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Brand { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public string Unit { get; set; } = "UN";
        public bool IsActive { get; set; } = true;

        /// <summary>Nome da categoria (somente leitura, vem da consulta; não é gravado).</summary>
        public string? CategoryName { get; set; }
    }
}
