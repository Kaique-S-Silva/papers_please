using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados da tabela users
    /// </summary>
    public class UserDAO
    {
        private const string BaseSql = @"SELECT user_id, full_name, username, password_hash, email, role,
                                       is_active, created_at, last_login_at
                                FROM users";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto User.
        /// </summary>
        private static User MapUser(MySqlDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt32("user_id"),
                FullName = reader.GetString("full_name"),
                Username = reader.GetString("username"),
                PasswordHash = reader.GetString("password_hash"),
                Email = reader.GetStringOrNull("email"),
                Role = Enum.Parse<UserRole>(reader.GetString("role")),
                IsActive = reader.GetBoolean("is_active"),
                CreatedAt = reader.GetDateTime("created_at"),
                LastLoginAt = reader.GetDateTimeOrNull("last_login_at")
            };
        }

        /// <summary>
        /// Adiciona os parâmetros comuns ao INSERT e ao UPDATE (a senha é tratada à parte).
        /// </summary>
        private static void AddParameters(MySqlCommand cmd, User user)
        {
            cmd.Parameters.AddWithValue("@fullName", user.FullName);
            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@email", user.Email.ToDbValue());
            cmd.Parameters.AddWithValue("@role", user.Role.ToString());
            cmd.Parameters.AddWithValue("@isActive", user.IsActive);
        }

        /// <summary>
        /// Executa um SELECT e devolve a lista de usuários.
        /// </summary>
        private static List<User> Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var users = new List<User>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(MapUser(reader));
                    }
                }
            }
            return users;
        }

        /// <summary>
        /// Retorna todos os usuários do banco de dados. Se onlyActive for true, retorna apenas os usuários ativos.
        /// </summary>
        public List<User> GetAllUsers(bool onlyActive = false)
        {
            string sql = BaseSql;
            sql += onlyActive ? " WHERE is_active = TRUE" : "";
            sql += " ORDER BY full_name ASC";
            return Query(sql);
        }

        /// <summary>
        /// Pesquisa usuários pelo nome, login ou e-mail (busca parcial).
        /// Se includeInactive for false, retorna apenas os ativos.
        /// </summary>
        public List<User> SearchUsers(string? text, bool includeInactive = true)
        {
            string sql = BaseSql + " WHERE (full_name LIKE @text OR username LIKE @text OR email LIKE @text)";
            sql += includeInactive ? "" : " AND is_active = TRUE";
            sql += " ORDER BY full_name ASC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@text", $"%{text?.Trim()}%"));
        }

        /// <summary>
        /// Retorna um usuário específico pelo seu ID. Retorna null se o usuário não for encontrado.
        /// </summary>
        public User? GetUserById(int userId)
        {
            const string sql = BaseSql + " WHERE user_id = @userId";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@userId", userId)).FirstOrDefault();
        }

        /// <summary>
        /// Retorna um usuário específico pelo seu nome de usuário. Retorna null se o usuário não for encontrado.
        /// </summary>
        public User? GetUserByUsername(string username)
        {
            const string sql = BaseSql + " WHERE username = @username";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@username", username)).FirstOrDefault();
        }

        /// <summary>
        /// Valida o login. Retorna o usuário se o username existir, estiver ativo e a senha conferir;
        /// caso contrário, retorna null. Em caso de sucesso, atualiza o last_login_at.
        /// </summary>
        public User? Authenticate(string username, string password)
        {
            var user = GetUserByUsername(username);
            if (user == null || !user.IsActive)
            {
                return null;
            }

            if (user.PasswordHash != PasswordHelper.HashPassword(password))
            {
                return null;
            }

            UpdateLastLogin(user.UserId);
            user.LastLoginAt = DateTime.Now;
            return user;
        }

        /// <summary>
        /// Registra a data/hora do último login do usuário.
        /// </summary>
        private static void UpdateLastLogin(int userId)
        {
            const string sql = @"UPDATE users
                                SET last_login_at = NOW()
                                WHERE user_id = @userId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Insere um novo usuário no banco de dados e retorna o ID gerado para o novo usuário.
        /// </summary>
        public int InsertUser(User user)
        {
            const string sql = @"INSERT INTO users (full_name, username, password_hash, email, role, is_active)
                                VALUES (@fullName, @username, @passwordHash, @email, @role, @isActive)";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, user);
                cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
                connection.Open();
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }

        /// <summary>
        /// Atualiza os dados de um usuário existente. Retorna true se a atualização foi bem-sucedida, false caso contrário.
        /// </summary>
        public bool UpdateUser(User user)
        {
            const string sql = @"UPDATE users
                                SET full_name = @fullName, username = @username, email = @email,
                                    role = @role, is_active = @isActive
                                WHERE user_id = @userId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, user);
                cmd.Parameters.AddWithValue("@userId", user.UserId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Altera a senha de um usuário. Recebe o hash já calculado. Retorna true se a operação foi bem-sucedida.
        /// </summary>
        public bool ChangePassword(int userId, string newPasswordHash)
        {
            const string sql = @"UPDATE users
                                SET password_hash = @passwordHash
                                WHERE user_id = @userId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@passwordHash", newPasswordHash);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Ativa ou desativa um usuário (exclusão lógica). Retorna true se a operação foi bem-sucedida.
        /// </summary>
        public bool SetUserActive(int userId, bool isActive)
        {
            const string sql = @"UPDATE users
                                SET is_active = @isActive
                                WHERE user_id = @userId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@isActive", isActive);
                cmd.Parameters.AddWithValue("@userId", userId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Apaga um usuário do banco de dados (exclusão física). Retorna true se a operação foi bem-sucedida.
        /// Lança MySqlException (Number 1451) se o usuário tiver vendas, pedidos ou movimentações;
        /// no geral, use SetUserActive(id, false).
        /// </summary>
        public bool DeleteUser(int userId)
        {
            const string sql = @"DELETE FROM users
                                WHERE user_id = @userId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
