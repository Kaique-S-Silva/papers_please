using System.Security.Cryptography;
using System.Text;

namespace papers_please.src.Util
{
    /// <summary>
    /// Utilitário para geração de hash de senhas.
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>
        /// Gera o hash SHA-256 da senha em hexadecimal minúsculo
        /// (mesmo formato do SHA2(senha, 256) do MySQL usado na massa de teste).
        /// </summary>
        public static string HashPassword(string password)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(hash).ToLower();
        }
    }
}
