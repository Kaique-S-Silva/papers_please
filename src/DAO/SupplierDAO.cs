using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados da tabela suppliers
    /// </summary>
    public class SupplierDAO
    {
        private const string BaseSql = @"SELECT supplier_id, legal_name, trade_name, cnpj, phone, email,
                                       address, contact_name, is_active, created_at
                                FROM suppliers";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto Supplier.
        /// </summary>
        private static Supplier MapSupplier(MySqlDataReader reader)
        {
            return new Supplier
            {
                SupplierId = reader.GetInt32("supplier_id"),
                LegalName = reader.GetString("legal_name"),
                TradeName = reader.GetStringOrNull("trade_name"),
                CNPJ = reader.GetString("cnpj"),
                Phone = reader.GetStringOrNull("phone"),
                Email = reader.GetStringOrNull("email"),
                Address = reader.GetStringOrNull("address"),
                ContactName = reader.GetStringOrNull("contact_name"),
                IsActive = reader.GetBoolean("is_active"),
                CreatedAt = reader.GetDateTime("created_at")
            };
        }

        /// <summary>
        /// Adiciona os parâmetros comuns ao INSERT e ao UPDATE.
        /// </summary>
        private static void AddParameters(MySqlCommand cmd, Supplier supplier)
        {
            cmd.Parameters.AddWithValue("@legalName", supplier.LegalName);
            cmd.Parameters.AddWithValue("@tradeName", supplier.TradeName.ToDbValue());
            cmd.Parameters.AddWithValue("@cnpj", supplier.CNPJ);
            cmd.Parameters.AddWithValue("@phone", supplier.Phone.ToDbValue());
            cmd.Parameters.AddWithValue("@email", supplier.Email.ToDbValue());
            cmd.Parameters.AddWithValue("@address", supplier.Address.ToDbValue());
            cmd.Parameters.AddWithValue("@contactName", supplier.ContactName.ToDbValue());
            cmd.Parameters.AddWithValue("@isActive", supplier.IsActive);
        }

        /// <summary>
        /// Executa um SELECT e devolve a lista de fornecedores.
        /// </summary>
        private static List<Supplier> Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var suppliers = new List<Supplier>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        suppliers.Add(MapSupplier(reader));
                    }
                }
            }
            return suppliers;
        }

        /// <summary>
        /// Retorna todos os fornecedores. Se onlyActive for true, retorna apenas os ativos.
        /// </summary>
        public List<Supplier> GetAllSuppliers(bool onlyActive = false)
        {
            string sql = BaseSql;
            sql += onlyActive ? " WHERE is_active = TRUE" : "";
            sql += " ORDER BY legal_name ASC";
            return Query(sql);
        }

        /// <summary>
        /// Pesquisa fornecedores pela razão social, nome fantasia ou CNPJ (busca parcial).
        /// Se includeInactive for false, retorna apenas os ativos.
        /// </summary>
        public List<Supplier> SearchSuppliers(string? text, bool includeInactive = true)
        {
            // Os parênteses garantem que o filtro de ativos valha para todas as condições do OR.
            string sql = BaseSql + " WHERE (legal_name LIKE @text OR trade_name LIKE @text OR cnpj LIKE @text)";
            sql += includeInactive ? "" : " AND is_active = TRUE";
            sql += " ORDER BY legal_name ASC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@text", $"%{text?.Trim()}%"));
        }

        /// <summary>
        /// Retorna um fornecedor pelo ID ou null se não existir.
        /// </summary>
        public Supplier? GetSupplierById(int supplierId)
        {
            const string sql = BaseSql + " WHERE supplier_id = @supplierId";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@supplierId", supplierId)).FirstOrDefault();
        }

        /// <summary>
        /// Insere um novo fornecedor e retorna o ID gerado.
        /// </summary>
        public int InsertSupplier(Supplier supplier)
        {
            const string sql = @"INSERT INTO suppliers (legal_name, trade_name, cnpj, phone, email, address, contact_name, is_active)
                                VALUES (@legalName, @tradeName, @cnpj, @phone, @email, @address, @contactName, @isActive)";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, supplier);
                connection.Open();
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }

        /// <summary>
        /// Atualiza um fornecedor existente. Retorna true se alguma linha foi alterada.
        /// </summary>
        public bool UpdateSupplier(Supplier supplier)
        {
            const string sql = @"UPDATE suppliers
                                SET legal_name = @legalName, trade_name = @tradeName, cnpj = @cnpj, phone = @phone,
                                    email = @email, address = @address, contact_name = @contactName, is_active = @isActive
                                WHERE supplier_id = @supplierId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, supplier);
                cmd.Parameters.AddWithValue("@supplierId", supplier.SupplierId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Ativa ou desativa um fornecedor. Retorna true se a operação foi bem-sucedida.
        /// </summary>
        public bool SetSupplierActive(int supplierId, bool isActive)
        {
            const string sql = @"UPDATE suppliers
                                SET is_active = @isActive
                                WHERE supplier_id = @supplierId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@isActive", isActive);
                cmd.Parameters.AddWithValue("@supplierId", supplierId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Apaga um fornecedor. Lança MySqlException (Number 1451) se ele tiver pedidos de compra;
        /// nesse caso, prefira SetSupplierActive(id, false).
        /// </summary>
        public bool DeleteSupplier(int supplierId)
        {
            const string sql = "DELETE FROM suppliers WHERE supplier_id = @supplierId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@supplierId", supplierId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
