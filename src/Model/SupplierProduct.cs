namespace papers_please.src.Model
{
    /// <summary>
    /// Representa a classe de produtos fornecidos por fornecedores do sistema.
    /// </summary>
    public class SupplierProduct
    {
        public int ProductId { get; set; }
        public int SupplierId { get; set; }
        public string? SupplierCode { get; set; }
        public decimal? CostPrice { get; set; }
        public int? DeliveryDays { get; set; }

        /// <summary>Nome do produto (somente leitura, vem da consulta; não é gravado).</summary>
        public string? ProductName { get; set; }
    }
}
