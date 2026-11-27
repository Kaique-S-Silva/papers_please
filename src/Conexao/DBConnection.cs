using MySql.Data.MySqlClient;

namespace papers_please.src.Conexao
{
    internal class DBConnection
    {
        private const string ConnectionString = "server=localhost;database=papers_please;user=SEU_USER;password=SUA_SENHA;SslMode=Disabled;AllowPublicKeyRetrieval=true";
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static Boolean TestConnection(out string errorMessage)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    errorMessage = string.Empty;
                    return true;
                }
            }
            catch (MySqlException ex)
            {
                errorMessage = ex.Message;
                return false;

            }
        }
    }
}
