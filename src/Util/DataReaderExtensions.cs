using MySql.Data.MySqlClient;

namespace papers_please.src.Util
{
    /// <summary>
    /// Métodos auxiliares para ler colunas que aceitam NULL do MySqlDataReader.
    /// Ex.: reader.GetStringOrNull("email") em vez de
    /// reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email").
    /// </summary>
    public static class DataReaderExtensions
    {
        public static string? GetStringOrNull(this MySqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetString(i);
        }

        public static int? GetInt32OrNull(this MySqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetInt32(i);
        }

        public static decimal? GetDecimalOrNull(this MySqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetDecimal(i);
        }

        public static DateTime? GetDateTimeOrNull(this MySqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetDateTime(i);
        }

        /// <summary>
        /// Converte um valor que pode ser null para o formato aceito pelo parâmetro do MySQL.
        /// </summary>
        public static object ToDbValue(this object? value)
        {
            return value ?? DBNull.Value;
        }
    }
}
