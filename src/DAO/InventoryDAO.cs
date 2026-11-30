using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados da tabela inventory (saldo de estoque) e registro de movimentações.
    /// </summary>
    public class InventoryDAO
    {
        private const string BaseSql = @"SELECT product_id, quantity, min_stock, location, updated_at
                                FROM inventory";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto Inventory.
        /// </summary>
        private static Inventory MapInventory(MySqlDataReader reader)
        {
            return new Inventory
            {
                ProductId = reader.GetInt32("product_id"),
                Quantity = reader.GetInt32("quantity"),
                MinStock = reader.GetInt32("min_stock"),
                Location = reader.GetStringOrNull("location"),
                UpdatedAt = reader.GetDateTimeOrNull("updated_at")
            };
        }

        private static List<Inventory> Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var list = new List<Inventory>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapInventory(reader));
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Retorna o estoque de todos os produtos.
        /// </summary>
        public List<Inventory> GetAllInventory()
        {
            return Query(BaseSql + " ORDER BY product_id");
        }

        /// <summary>
        /// Retorna o estoque de um produto ou null se não houver registro.
        /// </summary>
        public Inventory? GetInventoryByProductId(int productId)
        {
            const string sql = BaseSql + " WHERE product_id = @productId";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@productId", productId)).FirstOrDefault();
        }

        /// <summary>
        /// Retorna os produtos com estoque baixo (quantidade menor ou igual ao estoque mínimo).
        /// Para exibir com nome do produto, use ReportDAO.GetLowStockReport.
        /// </summary>
        public List<Inventory> GetLowStock()
        {
            return Query(BaseSql + " WHERE quantity <= min_stock ORDER BY quantity ASC");
        }

        /// <summary>
        /// Altera o estoque mínimo e a localização de um produto (não altera a quantidade).
        /// </summary>
        public bool UpdateInventorySettings(int productId, int minStock, string? location)
        {
            const string sql = @"UPDATE inventory
                                SET min_stock = @minStock, location = @location
                                WHERE product_id = @productId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@minStock", minStock);
                cmd.Parameters.AddWithValue("@location", location.ToDbValue());
                cmd.Parameters.AddWithValue("@productId", productId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Registra uma movimentação manual (entrada/saída por ajuste, perda ou devolução)
        /// em uma transação. Lança InvalidOperationException se for saída sem estoque suficiente.
        /// </summary>
        public void RegisterMovement(InventoryMovement movement)
        {
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        ApplyMovement(connection, transaction, movement);
                        transaction.Commit();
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
        /// Atualiza o saldo do produto e grava a movimentação, usando a conexão/transação recebida.
        /// Usado por RegisterMovement, SaleDAO e PurchaseOrderDAO para que tudo fique na mesma transação.
        /// </summary>
        internal static void ApplyMovement(MySqlConnection connection, MySqlTransaction transaction, InventoryMovement movement)
        {
            if (movement.Quantity <= 0)
            {
                throw new ArgumentException("A quantidade da movimentação deve ser maior que zero.");
            }

            // Lê o saldo atual travando a linha (FOR UPDATE) até o fim da transação,
            // para que duas vendas simultâneas não usem o mesmo estoque.
            int? currentQuantity;
            using (var cmd = new MySqlCommand(
                "SELECT quantity FROM inventory WHERE product_id = @productId FOR UPDATE", connection, transaction))
            {
                cmd.Parameters.AddWithValue("@productId", movement.ProductId);
                object? result = cmd.ExecuteScalar();
                currentQuantity = result == null ? null : Convert.ToInt32(result);
            }

            if (movement.MovementType == InventoryMovementType.EXIT)
            {
                int available = currentQuantity ?? 0;
                if (available < movement.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Estoque insuficiente para o produto {movement.ProductId}: disponível {available}, solicitado {movement.Quantity}.");
                }
            }

            int delta = movement.MovementType == InventoryMovementType.ENTRY ? movement.Quantity : -movement.Quantity;

            string sqlStock = currentQuantity == null
                ? "INSERT INTO inventory (product_id, quantity) VALUES (@productId, @delta)"
                : "UPDATE inventory SET quantity = quantity + @delta WHERE product_id = @productId";
            using (var cmd = new MySqlCommand(sqlStock, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@productId", movement.ProductId);
                cmd.Parameters.AddWithValue("@delta", delta);
                cmd.ExecuteNonQuery();
            }

            const string sqlMovement = @"INSERT INTO inventory_movements
                                    (product_id, user_id, type, quantity, reason, sale_id, purchase_order_id, observation)
                                VALUES (@productId, @userId, @type, @quantity, @reason, @saleId, @purchaseOrderId, @observation)";
            using (var cmd = new MySqlCommand(sqlMovement, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@productId", movement.ProductId);
                cmd.Parameters.AddWithValue("@userId", movement.UserId);
                cmd.Parameters.AddWithValue("@type", movement.MovementType.ToString());
                cmd.Parameters.AddWithValue("@quantity", movement.Quantity);
                cmd.Parameters.AddWithValue("@reason", movement.Reason.ToString());
                cmd.Parameters.AddWithValue("@saleId", movement.SaleId.ToDbValue());
                cmd.Parameters.AddWithValue("@purchaseOrderId", movement.PurchaseOrderId.ToDbValue());
                cmd.Parameters.AddWithValue("@observation", movement.Observation.ToDbValue());
                cmd.ExecuteNonQuery();
                movement.InventoryMovementId = (int)cmd.LastInsertedId;
            }
        }
    }
}
