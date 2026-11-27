namespace papers_please.src.Model
{
    public enum UserRole
    {
        ADMIN,
        SALESPERSON,
        STOCK_CLERK
    }

    /// <summary>
    /// Representa a classe de usuários do sistema.
    /// </summary>
    public class User
    { 
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? Email { get; set; }
        public UserRole Role { get; set; } = UserRole.SALESPERSON;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? LastLoginAt{ get; set; }

    }
}
