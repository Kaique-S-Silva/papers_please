using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Consultas da tabela inventory_movements (histórico de entradas e saídas).
    /// Para registrar uma movimentação, use InventoryDAO.RegisterMovement,
    /// que também atualiza o saldo do estoque.
    /// </summary>
    public class InventoryMovementDAO
    {
        private const string BaseSql = @"SELECT movement_id, product_id, user_id, type, quantity, reason,
                                       sale_id, purchase_order_id, observation, movement_date
                                FROM inventory_movements";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto InventoryMovement.
        /// </summary>
        private static InventoryMovement MapMovement(MySqlDataReader reader)
        {
            return new InventoryMovement
            {
                InventoryMovementId = reader.GetInt32("movement_id"),
                ProductId = reader.GetInt32("product_id"),
                UserId = reader.GetInt32("user_id"),
                MovementType = Enum.Parse<InventoryMovementType>(reader.GetString("type")),
                Quantity = reader.GetInt32("quantity"),
                Reason = Enum.Parse<ReasonForMovement>(reader.GetString("reason")),
                SaleId = reader.GetInt32OrNull("sale_id"),
                PurchaseOrderId = reader.GetInt32OrNull("purchase_order_id"),
                Observation = reader.GetStringOrNull("observation"),
                MovementDate = reader.GetDateTime("movement_date")
            };
        }

        private static List<InventoryMovement> Query(string sql, Action<MySqlCommand> addParameters)
        {
            var list = new List<InventoryMovement>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapMovement(reader));
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Retorna as movimentações de um produto, das mais recentes para as mais antigas.
        /// </summary>
        public List<InventoryMovement> GetMovementsByProduct(int productId)
        {
            const string sql = BaseSql + " WHERE product_id = @productId ORDER BY movement_date DESC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@productId", productId));
        }

        /// <summary>
        /// Retorna as movimentações de um período (datas inclusivas).
        /// </summary>
        public List<InventoryMovement> GetMovementsByPeriod(DateTime startDate, DateTime endDate)
        {
            const string sql = BaseSql + @" WHERE movement_date >= @start AND movement_date < @end
                                ORDER BY movement_date DESC";
            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@start", startDate.Date);
                cmd.Parameters.AddWithValue("@end", endDate.Date.AddDays(1));
            });
        }
    }
}
