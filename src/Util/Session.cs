using papers_please.src.Model;

namespace papers_please.src.Util
{
    /// <summary>
    /// Guarda a sessão do usuário atual.
    /// </summary>
    public static class Session
    {
        public static User? CurrentUser { get; set; }
    }
}
