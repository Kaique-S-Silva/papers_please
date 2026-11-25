using MySql.Data.MySqlClient;

namespace papers_please.src.Conexao
{
    internal class SQLConnection
    {
        public static MySqlConnection GetConnection()
        {
            string connectionString = "server=localhost;database=papers_please;user=SEU_USER;password=SUA_SENHA;SslMode=none";
            return new MySqlConnection(connectionString);
        }
    }
}
