using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados da tabela products.
    /// Ao cadastrar um produto, também cria o registro de estoque (inventory) dele.
    /// </summary>
    public class ProductDAO
    {
        // category_name vem por subconsulta (e não JOIN) para que os WHERE abaixo,
        // como "name LIKE" e "is_active", continuem se referindo só à tabela products.
        private const string BaseSql = @"SELECT product_id, category_id, bar_code, name, description, brand,
                                       cost_price, sale_price, unit, is_active,
                                       (SELECT c.name FROM categories c
                                         WHERE c.category_id = products.category_id) AS category_name
                                FROM products";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto Product.
        /// </summary>
        private static Product MapProduct(MySqlDataReader reader)
        {
            return new Product
            {
                ProductId = reader.GetInt32("product_id"),
                CategoryId = reader.GetInt32("category_id"),
                CategoryName = reader.GetStringOrNull("category_name"),
                BarCode = reader.GetStringOrNull("bar_code"),
                Name = reader.GetString("name"),
                Description = reader.GetStringOrNull("description"),
                Brand = reader.GetStringOrNull("brand"),
                CostPrice = reader.GetDecimal("cost_price"),
                SalePrice = reader.GetDecimal("sale_price"),
                Unit = reader.GetString("unit"),
                IsActive = reader.GetBoolean("is_active")
            };
        }

        /// <summary>
        /// Adiciona os parâmetros comuns ao INSERT e ao UPDATE.
        /// </summary>
        private static void AddParameters(MySqlCommand cmd, Product product)
        {
            cmd.Parameters.AddWithValue("@categoryId", product.CategoryId);
            cmd.Parameters.AddWithValue("@barCode", product.BarCode.ToDbValue());
            cmd.Parameters.AddWithValue("@name", product.Name);
            cmd.Parameters.AddWithValue("@description", product.Description.ToDbValue());
            cmd.Parameters.AddWithValue("@brand", product.Brand.ToDbValue());
            cmd.Parameters.AddWithValue("@costPrice", product.CostPrice);
            cmd.Parameters.AddWithValue("@salePrice", product.SalePrice);
            cmd.Parameters.AddWithValue("@unit", product.Unit);
            cmd.Parameters.AddWithValue("@isActive", product.IsActive);
        }

        /// <summary>
        /// Executa um SELECT e devolve a lista de produtos.
        /// </summary>
        private static List<Product> Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var products = new List<Product>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(MapProduct(reader));
                    }
                }
            }
            return products;
        }

        /// <summary>
        /// Retorna todos os produtos. Se onlyActive for true, retorna apenas os ativos.
        /// </summary>
        public List<Product> GetAllProducts(bool onlyActive = false)
        {
            string sql = BaseSql;
            sql += onlyActive ? " WHERE is_active = TRUE" : "";
            sql += " ORDER BY name ASC";
            return Query(sql);
        }

        /// <summary>
        /// Retorna os produtos de uma categoria.
        /// </summary>
        public List<Product> GetProductsByCategory(int categoryId)
        {
            const string sql = BaseSql + " WHERE category_id = @categoryId ORDER BY name ASC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@categoryId", categoryId));
        }

        /// <summary>
        /// Pesquisa produtos pelo nome, marca ou código de barras (busca parcial).
        /// </summary>
        public List<Product> SearchProducts(string text, bool onlyActive = false)
        {
            string sql = BaseSql + " WHERE (name LIKE @text OR brand LIKE @text OR bar_code LIKE @text)";
            sql += onlyActive ? " AND is_active = TRUE" : "";
            sql += " ORDER BY name ASC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@text", "%" + text + "%"));
        }

        /// <summary>
        /// Retorna um produto pelo ID ou null se não existir.
        /// </summary>
        public Product? GetProductById(int productId)
        {
            const string sql = BaseSql + " WHERE product_id = @productId";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@productId", productId)).FirstOrDefault();
        }

        /// <summary>
        /// Retorna um produto pelo código de barras ou null se não existir.
        /// </summary>
        public Product? GetProductByBarCode(string barCode)
        {
            const string sql = BaseSql + " WHERE bar_code = @barCode";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@barCode", barCode)).FirstOrDefault();
        }

        /// <summary>
        /// Insere um novo produto e cria o registro de estoque dele (quantidade 0) na mesma transação.
        /// Retorna o ID gerado.
        /// </summary>
        public int InsertProduct(Product product, int minStock = 5, string? location = null)
        {
            const string sqlProduct = @"INSERT INTO products (category_id, bar_code, name, description, brand,
                                                       cost_price, sale_price, unit, is_active)
                                VALUES (@categoryId, @barCode, @name, @description, @brand,
                                        @costPrice, @salePrice, @unit, @isActive)";
            const string sqlInventory = @"INSERT INTO inventory (product_id, quantity, min_stock, location)
                                VALUES (@productId, 0, @minStock, @location)";

            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int productId;
                        using (var cmd = new MySqlCommand(sqlProduct, connection, transaction))
                        {
                            AddParameters(cmd, product);
                            cmd.ExecuteNonQuery();
                            productId = (int)cmd.LastInsertedId;
                        }

                        using (var cmd = new MySqlCommand(sqlInventory, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@productId", productId);
                            cmd.Parameters.AddWithValue("@minStock", minStock);
                            cmd.Parameters.AddWithValue("@location", location.ToDbValue());
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return productId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Atualiza um produto existente. Retorna true se alguma linha foi alterada.
        /// </summary>
        public bool UpdateProduct(Product product)
        {
            const string sql = @"UPDATE products
                                SET category_id = @categoryId, bar_code = @barCode, name = @name,
                                    description = @description, brand = @brand, cost_price = @costPrice,
                                    sale_price = @salePrice, unit = @unit, is_active = @isActive
                                WHERE product_id = @productId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, product);
                cmd.Parameters.AddWithValue("@productId", product.ProductId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Ativa ou desativa um produto. Retorna true se a operação foi bem-sucedida.
        /// </summary>
        public bool SetProductActive(int productId, bool isActive)
        {
            const string sql = @"UPDATE products
                                SET is_active = @isActive
                                WHERE product_id = @productId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@isActive", isActive);
                cmd.Parameters.AddWithValue("@productId", productId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Apaga um produto (o estoque, fornecedores e promoções dele são apagados em cascata).
        /// Lança MySqlException (Number 1451) se ele tiver vendas, pedidos ou movimentações;
        /// nesse caso, prefira SetProductActive(id, false).
        /// </summary>
        public bool DeleteProduct(int productId)
        {
            const string sql = "DELETE FROM products WHERE product_id = @productId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@productId", productId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
