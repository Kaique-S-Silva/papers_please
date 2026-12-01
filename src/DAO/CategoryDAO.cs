using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados da tabela categories
    /// </summary>
    public class CategoryDAO
    {
        private const string BaseSql = @"SELECT category_id, name, description, is_active
                                FROM categories";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto Category.
        /// </summary>
        private static Category MapCategory(MySqlDataReader reader)
        {
            return new Category
            {
                CategoryId = reader.GetInt32("category_id"),
                Name = reader.GetString("name"),
                Description = reader.GetStringOrNull("description"),
                IsActive = reader.GetBoolean("is_active")
            };
        }

        /// <summary>
        /// Adiciona os parâmetros comuns ao INSERT e ao UPDATE.
        /// </summary>
        private static void AddParameters(MySqlCommand cmd, Category category)
        {
            cmd.Parameters.AddWithValue("@name", category.Name);
            cmd.Parameters.AddWithValue("@description", category.Description.ToDbValue());
            cmd.Parameters.AddWithValue("@isActive", category.IsActive);
        }

        /// <summary>
        /// Executa um SELECT e devolve a lista de categorias.
        /// </summary>
        private static List<Category> Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var categories = new List<Category>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(MapCategory(reader));
                    }
                }
            }
            return categories;
        }

        /// <summary>
        /// Retorna todas as categorias do banco de dados. Se onlyActive for true, retorna apenas as categorias ativas.
        /// </summary>
        public List<Category> GetAllCategories(bool onlyActive = false)
        {
            string sql = BaseSql;
            sql += onlyActive ? " WHERE is_active = TRUE" : "";
            sql += " ORDER BY name ASC";
            return Query(sql);
        }

        /// <summary>
        /// Pesquisa categorias cujo nome contenha o texto informado.
        /// Se includeInactive for false, retorna apenas as ativas.
        /// </summary>
        public List<Category> SearchCategories(string? term, bool includeInactive)
        {
            string sql = BaseSql + " WHERE name LIKE @term";
            sql += includeInactive ? "" : " AND is_active = TRUE";
            sql += " ORDER BY name ASC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@term", $"%{term?.Trim()}%"));
        }

        /// <summary>
        /// Retorna uma categoria específica pelo seu ID. Retorna null se a categoria não for encontrada.
        /// </summary>
        public Category? GetCategoryById(int categoryId)
        {
            const string sql = BaseSql + " WHERE category_id = @categoryId";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@categoryId", categoryId)).FirstOrDefault();
        }

        /// <summary>
        /// Insere uma nova categoria no banco de dados e retorna o ID gerado para a nova categoria.
        /// </summary>
        public int InsertCategory(Category category)
        {
            const string sql = @"INSERT INTO categories (name, description, is_active)
                                VALUES (@name, @description, @isActive)";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, category);
                connection.Open();
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }

        /// <summary>
        /// Atualiza uma categoria existente no banco de dados. Retorna true se a operação foi bem-sucedida, caso contrário, retorna false.
        /// </summary>
        public bool UpdateCategory(Category category)
        {
            const string sql = @"UPDATE categories
                                SET name = @name, description = @description, is_active = @isActive
                                WHERE category_id = @categoryId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, category);
                cmd.Parameters.AddWithValue("@categoryId", category.CategoryId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Ativa ou desativa uma categoria (exclusão lógica). Retorna true se a operação foi bem-sucedida.
        /// </summary>
        public bool SetCategoryActive(int categoryId, bool isActive)
        {
            const string sql = @"UPDATE categories
                                SET is_active = @isActive
                                WHERE category_id = @categoryId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@isActive", isActive);
                cmd.Parameters.AddWithValue("@categoryId", categoryId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Apaga uma categoria do banco de dados (exclusão física). Retorna true se a operação foi bem-sucedida.
        /// Lança MySqlException (Number 1451) se houver produtos na categoria;
        /// no geral, use SetCategoryActive(id, false).
        /// </summary>
        public bool DeleteCategory(int categoryId)
        {
            const string sql = @"DELETE FROM categories
                                WHERE category_id = @categoryId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@categoryId", categoryId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
