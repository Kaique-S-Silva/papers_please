using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados da tabela customers
    /// </summary>
    public class CustomerDAO
    {
        private const string BaseSql = @"SELECT customer_id, full_name, cpf, phone, email, address,
                                       city, uf, cep, is_active, created_at
                                FROM customers";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto Customer.
        /// </summary>
        private static Customer MapCustomer(MySqlDataReader reader)
        {
            return new Customer
            {
                CustomerId = reader.GetInt32("customer_id"),
                FullName = reader.GetString("full_name"),
                CPF = reader.GetStringOrNull("cpf"),
                Phone = reader.GetStringOrNull("phone"),
                Email = reader.GetStringOrNull("email"),
                Address = reader.GetStringOrNull("address"),
                City = reader.GetStringOrNull("city"),
                UF = reader.GetStringOrNull("uf"),
                CEP = reader.GetStringOrNull("cep"),
                IsActive = reader.GetBoolean("is_active"),
                CreatedAt = reader.GetDateTime("created_at")
            };
        }

        /// <summary>
        /// Adiciona os parâmetros comuns ao INSERT e ao UPDATE.
        /// </summary>
        private static void AddParameters(MySqlCommand cmd, Customer customer)
        {
            cmd.Parameters.AddWithValue("@fullName", customer.FullName);
            cmd.Parameters.AddWithValue("@cpf", customer.CPF.ToDbValue());
            cmd.Parameters.AddWithValue("@phone", customer.Phone.ToDbValue());
            cmd.Parameters.AddWithValue("@email", customer.Email.ToDbValue());
            cmd.Parameters.AddWithValue("@address", customer.Address.ToDbValue());
            cmd.Parameters.AddWithValue("@city", customer.City.ToDbValue());
            cmd.Parameters.AddWithValue("@uf", customer.UF.ToDbValue());
            cmd.Parameters.AddWithValue("@cep", customer.CEP.ToDbValue());
            cmd.Parameters.AddWithValue("@isActive", customer.IsActive);
        }

        /// <summary>
        /// Executa um SELECT e devolve a lista de clientes.
        /// </summary>
        private static List<Customer> Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var customers = new List<Customer>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(MapCustomer(reader));
                    }
                }
            }
            return customers;
        }

        /// <summary>
        /// Retorna todos os clientes. Se onlyActive for true, retorna apenas os ativos.
        /// </summary>
        public List<Customer> GetAllCustomers(bool onlyActive = false)
        {
            string sql = BaseSql;
            sql += onlyActive ? " WHERE is_active = TRUE" : "";
            sql += " ORDER BY full_name ASC";
            return Query(sql);
        }

        /// <summary>
        /// Pesquisa clientes pelo nome ou CPF (busca parcial).
        /// Se includeInactive for false, retorna apenas os ativos.
        /// </summary>
        public List<Customer> SearchCustomers(string? text, bool includeInactive = true)
        {
            // Os parênteses garantem que o filtro de ativos valha para as duas condições do OR.
            string sql = BaseSql + " WHERE (full_name LIKE @text OR cpf LIKE @text)";
            sql += includeInactive ? "" : " AND is_active = TRUE";
            sql += " ORDER BY full_name ASC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@text", $"%{text?.Trim()}%"));
        }

        /// <summary>
        /// Retorna um cliente pelo ID ou null se não existir.
        /// </summary>
        public Customer? GetCustomerById(int customerId)
        {
            const string sql = BaseSql + " WHERE customer_id = @customerId";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@customerId", customerId)).FirstOrDefault();
        }

        /// <summary>
        /// Retorna um cliente pelo CPF ou null se não existir.
        /// </summary>
        public Customer? GetCustomerByCpf(string cpf)
        {
            const string sql = BaseSql + " WHERE cpf = @cpf";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@cpf", cpf)).FirstOrDefault();
        }

        /// <summary>
        /// Insere um novo cliente e retorna o ID gerado.
        /// </summary>
        public int InsertCustomer(Customer customer)
        {
            const string sql = @"INSERT INTO customers (full_name, cpf, phone, email, address, city, uf, cep, is_active)
                                VALUES (@fullName, @cpf, @phone, @email, @address, @city, @uf, @cep, @isActive)";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, customer);
                connection.Open();
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }

        /// <summary>
        /// Atualiza um cliente existente. Retorna true se alguma linha foi alterada.
        /// </summary>
        public bool UpdateCustomer(Customer customer)
        {
            const string sql = @"UPDATE customers
                                SET full_name = @fullName, cpf = @cpf, phone = @phone, email = @email,
                                    address = @address, city = @city, uf = @uf, cep = @cep, is_active = @isActive
                                WHERE customer_id = @customerId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, customer);
                cmd.Parameters.AddWithValue("@customerId", customer.CustomerId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Ativa ou desativa um cliente. Retorna true se a operação foi bem-sucedida.
        /// </summary>
        public bool SetCustomerActive(int customerId, bool isActive)
        {
            const string sql = @"UPDATE customers
                                SET is_active = @isActive
                                WHERE customer_id = @customerId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@isActive", isActive);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Apaga um cliente. Lança MySqlException (Number 1451) se ele tiver vendas;
        /// nesse caso, prefira SetCustomerActive(id, false).
        /// </summary>
        public bool DeleteCustomer(int customerId)
        {
            const string sql = "DELETE FROM customers WHERE customer_id = @customerId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
