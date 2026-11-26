using MySql.Data.MySqlClient;

namespace papers_please.src.Conexao
{
    internal class SQLConnection
    {
        private const string ConnectionString = "server=localhost;database=papers_please;user=SEU_USER;password=SUA_SENHA;SslMode=Disabled;AllowPublicKeyRetrieval=true";
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
