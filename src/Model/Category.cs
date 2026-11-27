namespace papers_please.src.Model
{
    /// <summary>
    /// Representa a classe de categorias do sistema.
    /// </summary>
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
