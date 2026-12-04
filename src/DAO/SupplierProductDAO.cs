using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados da tabela supplier_products (N:N fornecedor x produto).
    /// </summary>
    public class SupplierProductDAO
    {
        // product_name vem por subconsulta (e não JOIN) para os WHERE abaixo continuarem
        // se referindo só à tabela supplier_products, como no ProductDAO.
        private const string BaseSql = @"SELECT supplier_id, product_id, supplier_code, cost_price, delivery_days,
                                       (SELECT p.name FROM products p
                                         WHERE p.product_id = supplier_products.product_id) AS product_name
                                FROM supplier_products";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto SupplierProduct.
        /// </summary>
        private static SupplierProduct MapSupplierProduct(MySqlDataReader reader)
        {
            return new SupplierProduct
            {
                SupplierId = reader.GetInt32("supplier_id"),
                ProductId = reader.GetInt32("product_id"),
                SupplierCode = reader.GetStringOrNull("supplier_code"),
                CostPrice = reader.GetDecimalOrNull("cost_price"),
                DeliveryDays = reader.GetInt32OrNull("delivery_days"),
                ProductName = reader.GetStringOrNull("product_name")
            };
        }

        /// <summary>
        /// Executa um SELECT e devolve a lista de vínculos.
        /// </summary>
        private static List<SupplierProduct> Query(string sql, Action<MySqlCommand> addParameters)
        {
            var list = new List<SupplierProduct>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapSupplierProduct(reader));
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Retorna os produtos fornecidos por um fornecedor, em ordem alfabética.
        /// </summary>
        public List<SupplierProduct> GetBySupplier(int supplierId)
        {
            const string sql = BaseSql + " WHERE supplier_id = @supplierId ORDER BY product_name ASC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@supplierId", supplierId));
        }

        /// <summary>
        /// Retorna os fornecedores de um produto, do menor custo para o maior.
        /// </summary>
        public List<SupplierProduct> GetByProduct(int productId)
        {
            const string sql = BaseSql + " WHERE product_id = @productId ORDER BY cost_price ASC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@productId", productId));
        }

        /// <summary>
        /// Vincula um produto a um fornecedor. Lança MySqlException (Number 1062) se o vínculo já existir.
        /// </summary>
        public void InsertSupplierProduct(SupplierProduct item)
        {
            const string sql = @"INSERT INTO supplier_products (supplier_id, product_id, supplier_code, cost_price, delivery_days)
                                VALUES (@supplierId, @productId, @supplierCode, @costPrice, @deliveryDays)";
            Execute(sql, item);
        }

        /// <summary>
        /// Atualiza os dados de um vínculo fornecedor x produto. Retorna true se alguma linha foi alterada.
        /// </summary>
        public bool UpdateSupplierProduct(SupplierProduct item)
        {
            const string sql = @"UPDATE supplier_products
                                SET supplier_code = @supplierCode, cost_price = @costPrice, delivery_days = @deliveryDays
                                WHERE supplier_id = @supplierId AND product_id = @productId";
            return Execute(sql, item) > 0;
        }

        /// <summary>
        /// Remove o vínculo entre um fornecedor e um produto.
        /// </summary>
        public bool DeleteSupplierProduct(int supplierId, int productId)
        {
            const string sql = @"DELETE FROM supplier_products
                                WHERE supplier_id = @supplierId AND product_id = @productId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@supplierId", supplierId);
                cmd.Parameters.AddWithValue("@productId", productId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static int Execute(string sql, SupplierProduct item)
        {
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@supplierId", item.SupplierId);
                cmd.Parameters.AddWithValue("@productId", item.ProductId);
                cmd.Parameters.AddWithValue("@supplierCode", item.SupplierCode.ToDbValue());
                cmd.Parameters.AddWithValue("@costPrice", item.CostPrice.ToDbValue());
                cmd.Parameters.AddWithValue("@deliveryDays", item.DeliveryDays.ToDbValue());
                connection.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
