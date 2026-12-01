using System.Net.Mail;

namespace papers_please.src.Util
{
    /// <summary>
    /// Regras de validação reaproveitadas pelos cadastros (CPF, CNPJ, e-mail, CEP).
    /// </summary>

    public static class Validador
    {
        public static string SomenteDigitos(string? texto) =>
            new string((texto ?? string.Empty).Where(char.IsDigit).ToArray());

        public static bool CpfValido(string? cpf) => TemDigitos(cpf, 11);

        public static bool CnpjValido(string? cnpj) => TemDigitos(cnpj, 14);

        public static bool CepValido(string? cep) => SomenteDigitos(cep).Length == 8;

        public static bool EmailValido(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var endereco = new MailAddress(email.Trim());
                return endereco.Address == email.Trim() && endereco.Host.Contains('.');
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool TemDigitos(string? texto, int quantidade)
        {
            string digitos = SomenteDigitos(texto);
            return digitos.Length == quantidade && digitos.Distinct().Count() > 1;
        }
    }
}
