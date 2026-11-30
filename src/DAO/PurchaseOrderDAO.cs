using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados das tabelas purchase_orders e purchase_order_items.
    /// Fluxo: CreateOrder (OPEN) -> ReceiveOrder (RECEIVED, dá entrada no estoque) ou CancelOrder (CANCELED).
    /// </summary>
    public class PurchaseOrderDAO
    {
        private const string BaseSql = @"SELECT purchase_order_id, supplier_id, user_id, order_date, receive_date,
                                       total_value, status, observation
                                FROM purchase_orders";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto PurchaseOrder.
        /// </summary>
        private static PurchaseOrder MapPurchaseOrder(MySqlDataReader reader)
        {
            return new PurchaseOrder
            {
                PurchaseOrderId = reader.GetInt32("purchase_order_id"),
                SupplierId = reader.GetInt32("supplier_id"),
                UserId = reader.GetInt32("user_id"),
                OrderDate = reader.GetDateTime("order_date"),
                ReceiveDate = reader.GetDateTimeOrNull("receive_date"),
                TotalValue = reader.GetDecimal("total_value"),
                Status = Enum.Parse<PurchaseOrderStatus>(reader.GetString("status")),
                Observation = reader.GetStringOrNull("observation")
            };
        }

        private static List<PurchaseOrder> Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var orders = new List<PurchaseOrder>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(MapPurchaseOrder(reader));
                    }
                }
            }
            return orders;
        }

        /// <summary>
        /// Retorna os pedidos de compra mais recentes (por padrão, os 100 últimos).
        /// Use GetPurchaseOrdersByPeriod para consultar períodos maiores.
        /// </summary>
        public List<PurchaseOrder> GetRecentPurchaseOrders(int limit = 100)
        {
            const string sql = BaseSql + " ORDER BY order_date DESC LIMIT @limit";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@limit", limit));
        }

        /// <summary>
        /// Retorna os pedidos de compra de um período (datas inclusivas).
        /// </summary>
        public List<PurchaseOrder> GetPurchaseOrdersByPeriod(DateTime startDate, DateTime endDate)
        {
            const string sql = BaseSql + @" WHERE order_date >= @start AND order_date < @end
                                ORDER BY order_date DESC";
            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@start", startDate.Date);
                cmd.Parameters.AddWithValue("@end", endDate.Date.AddDays(1));
            });
        }

        /// <summary>
        /// Retorna os pedidos com determinado status (ex.: OPEN para os pendentes de recebimento).
        /// </summary>
        public List<PurchaseOrder> GetPurchaseOrdersByStatus(PurchaseOrderStatus status)
        {
            const string sql = BaseSql + " WHERE status = @status ORDER BY order_date DESC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@status", status.ToString()));
        }

        /// <summary>
        /// Retorna um pedido pelo ID ou null se não existir.
        /// </summary>
        public PurchaseOrder? GetPurchaseOrderById(int purchaseOrderId)
        {
            const string sql = BaseSql + " WHERE purchase_order_id = @id";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@id", purchaseOrderId)).FirstOrDefault();
        }

        /// <summary>
        /// Retorna os itens de um pedido de compra.
        /// </summary>
        public List<PurchaseOrderItem> GetPurchaseOrderItems(int purchaseOrderId)
        {
            const string sql = @"SELECT purchase_order_id, product_id, quantity, unit_cost, subtotal
                                FROM purchase_order_items
                                WHERE purchase_order_id = @id";
            var items = new List<PurchaseOrderItem>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@id", purchaseOrderId);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new PurchaseOrderItem
                        {
                            PurchaseOrderId = reader.GetInt32("purchase_order_id"),
                            ProductId = reader.GetInt32("product_id"),
                            Quantity = reader.GetInt32("quantity"),
                            UnitCost = reader.GetDecimal("unit_cost"),
                            Subtotal = reader.GetDecimal("subtotal")
                        });
                    }
                }
            }
            return items;
        }

        /// <summary>
        /// Grava um novo pedido (status OPEN) com seus itens em uma transação.
        /// O subtotal de cada item e o total do pedido são calculados aqui. Retorna o ID do pedido.
        /// O estoque só muda quando o pedido for recebido (ReceiveOrder).
        /// </summary>
        public int CreatePurchaseOrder(PurchaseOrder order, List<PurchaseOrderItem> items)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("O pedido precisa ter pelo menos um item.");
            if (items.Select(i => i.ProductId).Distinct().Count() != items.Count)
                throw new ArgumentException("O mesmo produto aparece mais de uma vez no pedido.");
            if (items.Any(i => i.Quantity <= 0 || i.UnitCost < 0))
                throw new ArgumentException("Quantidade ou custo de item inválido.");

            foreach (var item in items)
            {
                item.Subtotal = item.Quantity * item.UnitCost;
            }
            order.TotalValue = items.Sum(i => i.Subtotal);

            const string sqlOrder = @"INSERT INTO purchase_orders (supplier_id, user_id, order_date, total_value, status, observation)
                                VALUES (@supplierId, @userId, @orderDate, @totalValue, 'OPEN', @observation)";
            const string sqlItem = @"INSERT INTO purchase_order_items (purchase_order_id, product_id, quantity, unit_cost, subtotal)
                                VALUES (@orderId, @productId, @quantity, @unitCost, @subtotal)";

            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new MySqlCommand(sqlOrder, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@supplierId", order.SupplierId);
                            cmd.Parameters.AddWithValue("@userId", order.UserId);
                            cmd.Parameters.AddWithValue("@orderDate", order.OrderDate);
                            cmd.Parameters.AddWithValue("@totalValue", order.TotalValue);
                            cmd.Parameters.AddWithValue("@observation", order.Observation.ToDbValue());
                            cmd.ExecuteNonQuery();
                            order.PurchaseOrderId = (int)cmd.LastInsertedId;
                        }

                        foreach (var item in items)
                        {
                            item.PurchaseOrderId = order.PurchaseOrderId;
                            using (var cmd = new MySqlCommand(sqlItem, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@orderId", item.PurchaseOrderId);
                                cmd.Parameters.AddWithValue("@productId", item.ProductId);
                                cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                                cmd.Parameters.AddWithValue("@unitCost", item.UnitCost);
                                cmd.Parameters.AddWithValue("@subtotal", item.Subtotal);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        order.Status = PurchaseOrderStatus.OPEN;
                        return order.PurchaseOrderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        order.PurchaseOrderId = 0;
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Recebe um pedido em aberto em uma transação: dá entrada no estoque de cada item
        /// (movimentação ENTRY / PURCHASE), muda o status para RECEIVED e grava a data de recebimento.
        /// Retorna false se o pedido não existir ou não estiver OPEN.
        /// </summary>
        public bool ReceivePurchaseOrder(int purchaseOrderId, int userId)
        {
            var items = GetPurchaseOrderItems(purchaseOrderId);

            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new MySqlCommand(
                            @"UPDATE purchase_orders SET status = 'RECEIVED', receive_date = NOW()
                              WHERE purchase_order_id = @id AND status = 'OPEN'",
                            connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", purchaseOrderId);
                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }

                        foreach (var item in items)
                        {
                            InventoryDAO.ApplyMovement(connection, transaction, new InventoryMovement
                            {
                                ProductId = item.ProductId,
                                UserId = userId,
                                MovementType = InventoryMovementType.ENTRY,
                                Quantity = item.Quantity,
                                Reason = ReasonForMovement.PURCHASE,
                                PurchaseOrderId = purchaseOrderId
                            });
                        }

                        transaction.Commit();
                        return true;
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
        /// Cancela um pedido em aberto (não mexe no estoque, pois ele ainda não foi recebido).
        /// Retorna false se o pedido não existir ou não estiver OPEN.
        /// </summary>
        public bool CancelPurchaseOrder(int purchaseOrderId)
        {
            const string sql = @"UPDATE purchase_orders SET status = 'CANCELED'
                                WHERE purchase_order_id = @id AND status = 'OPEN'";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@id", purchaseOrderId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
