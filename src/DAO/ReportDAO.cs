using System.Data;
using MySql.Data.MySqlClient;
using papers_please.src.Conexao;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Consultas de relatórios e do dashboard.
    /// </summary>
    public class ReportDAO
    {
        private static DataTable Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var table = new DataTable();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        private static void AddPeriod(MySqlCommand cmd, DateTime startDate, DateTime endDate)
        {
            cmd.Parameters.AddWithValue("@start", startDate.Date);
            cmd.Parameters.AddWithValue("@end", endDate.Date.AddDays(1));
        }

        /// <summary>
        /// Histórico de vendas do período com nome do cliente e do vendedor.
        /// </summary>
        public DataTable GetSalesHistory(DateTime startDate, DateTime endDate)
        {
            const string sql = @"SELECT s.sale_id        AS 'Venda',
                                       s.sale_date      AS 'Data',
                                       COALESCE(c.full_name, 'Consumidor final') AS 'Cliente',
                                       u.full_name      AS 'Vendedor',
                                       s.subtotal       AS 'Subtotal',
                                       s.discount       AS 'Desconto',
                                       s.total_value    AS 'Total',
                                       s.payment_method AS 'Pagamento',
                                       s.status         AS 'Status'
                                FROM sales s
                                LEFT JOIN customers c ON c.customer_id = s.customer_id
                                JOIN users u ON u.user_id = s.user_id
                                WHERE s.sale_date >= @start AND s.sale_date < @end
                                ORDER BY s.sale_date DESC";
            return Query(sql, cmd => AddPeriod(cmd, startDate, endDate));
        }

        /// <summary>
        /// Itens de uma venda com o nome do produto (para a tela de detalhes da venda).
        /// </summary>
        public DataTable GetSaleItemsDetail(int saleId)
        {
            const string sql = @"SELECT p.name        AS 'Produto',
                                       si.quantity   AS 'Qtd',
                                       si.unit_price AS 'Preço unit.',
                                       si.discount   AS 'Desconto',
                                       si.subtotal   AS 'Subtotal'
                                FROM sale_items si
                                JOIN products p ON p.product_id = si.product_id
                                WHERE si.sale_id = @saleId
                                ORDER BY p.name";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@saleId", saleId));
        }

        /// <summary>
        /// Total vendido por dia no período (somente vendas concluídas).
        /// </summary>
        public DataTable GetSalesByDay(DateTime startDate, DateTime endDate)
        {
            const string sql = @"SELECT DATE(sale_date)   AS 'Dia',
                                       COUNT(*)          AS 'Vendas',
                                       SUM(total_value)  AS 'Total'
                                FROM sales
                                WHERE status = 'COMPLETED' AND sale_date >= @start AND sale_date < @end
                                GROUP BY DATE(sale_date)
                                ORDER BY DATE(sale_date)";
            return Query(sql, cmd => AddPeriod(cmd, startDate, endDate));
        }

        /// <summary>
        /// Produtos mais vendidos no período (somente vendas concluídas).
        /// </summary>
        public DataTable GetTopProducts(DateTime startDate, DateTime endDate, int limit = 10)
        {
            const string sql = @"SELECT p.name           AS 'Produto',
                                       SUM(si.quantity) AS 'Qtd vendida',
                                       SUM(si.subtotal) AS 'Faturamento'
                                FROM sale_items si
                                JOIN sales s    ON s.sale_id = si.sale_id
                                JOIN products p ON p.product_id = si.product_id
                                WHERE s.status = 'COMPLETED' AND s.sale_date >= @start AND s.sale_date < @end
                                GROUP BY p.product_id, p.name
                                ORDER BY SUM(si.quantity) DESC
                                LIMIT @limit";
            return Query(sql, cmd =>
            {
                AddPeriod(cmd, startDate, endDate);
                cmd.Parameters.AddWithValue("@limit", limit);
            });
        }

        /// <summary>
        /// Total vendido por forma de pagamento no período (somente vendas concluídas).
        /// </summary>
        public DataTable GetSalesByPaymentMethod(DateTime startDate, DateTime endDate)
        {
            const string sql = @"SELECT payment_method   AS 'Pagamento',
                                       COUNT(*)         AS 'Vendas',
                                       SUM(total_value) AS 'Total'
                                FROM sales
                                WHERE status = 'COMPLETED' AND sale_date >= @start AND sale_date < @end
                                GROUP BY payment_method
                                ORDER BY SUM(total_value) DESC";
            return Query(sql, cmd => AddPeriod(cmd, startDate, endDate));
        }

        /// <summary>
        /// Posição do estoque de todos os produtos ativos, com categoria.
        /// </summary>
        public DataTable GetStockPosition()
        {
            const string sql = @"SELECT p.product_id AS 'Código',
                                       p.name       AS 'Produto',
                                       c.name       AS 'Categoria',
                                       i.quantity   AS 'Qtd',
                                       i.min_stock  AS 'Mínimo',
                                       i.location   AS 'Local',
                                       CASE WHEN i.quantity <= i.min_stock THEN 'BAIXO' ELSE 'OK' END AS 'Situação'
                                FROM inventory i
                                JOIN products p   ON p.product_id = i.product_id
                                JOIN categories c ON c.category_id = p.category_id
                                WHERE p.is_active = TRUE
                                ORDER BY p.name";
            return Query(sql);
        }

        /// <summary>
        /// Produtos ativos com estoque baixo (quantidade menor ou igual ao mínimo).
        /// </summary>
        public DataTable GetLowStockReport()
        {
            const string sql = @"SELECT p.product_id AS 'Código',
                                       p.name       AS 'Produto',
                                       i.quantity   AS 'Qtd',
                                       i.min_stock  AS 'Mínimo',
                                       (i.min_stock - i.quantity) AS 'Faltam p/ mínimo'
                                FROM inventory i
                                JOIN products p ON p.product_id = i.product_id
                                WHERE p.is_active = TRUE AND i.quantity <= i.min_stock
                                ORDER BY i.quantity ASC, p.name";
            return Query(sql);
        }

        /// <summary>
        /// Histórico de movimentações de estoque do período com nomes de produto e usuário.
        /// </summary>
        public DataTable GetMovementsReport(DateTime startDate, DateTime endDate)
        {
            const string sql = @"SELECT m.movement_date AS 'Data',
                                       p.name          AS 'Produto',
                                       m.type          AS 'Tipo',
                                       m.reason        AS 'Motivo',
                                       m.quantity      AS 'Qtd',
                                       u.full_name     AS 'Usuário',
                                       m.sale_id       AS 'Venda',
                                       m.purchase_order_id AS 'Pedido',
                                       m.observation   AS 'Observação'
                                FROM inventory_movements m
                                JOIN products p ON p.product_id = m.product_id
                                JOIN users u    ON u.user_id = m.user_id
                                WHERE m.movement_date >= @start AND m.movement_date < @end
                                ORDER BY m.movement_date DESC";
            return Query(sql, cmd => AddPeriod(cmd, startDate, endDate));
        }

        /// <summary>
        /// Últimas movimentações de um produto (extrato do estoque), da mais recente para a mais antiga.
        /// </summary>
        public DataTable GetProductMovements(int productId, int limit = 200)
        {
            const string sql = @"SELECT m.movement_date AS 'Data',
                                       m.type          AS 'Tipo',
                                       m.reason        AS 'Motivo',
                                       m.quantity      AS 'Qtd',
                                       u.full_name     AS 'Usuário',
                                       m.sale_id       AS 'Venda',
                                       m.purchase_order_id AS 'Pedido',
                                       m.observation   AS 'Observação'
                                FROM inventory_movements m
                                JOIN users u ON u.user_id = m.user_id
                                WHERE m.product_id = @productId
                                ORDER BY m.movement_date DESC, m.movement_id DESC
                                LIMIT @limit";
            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@productId", productId);
                cmd.Parameters.AddWithValue("@limit", limit);
            });
        }

        /// <summary>
        /// Pedidos de compra do período (pela data do pedido) com o nome do fornecedor e de quem pediu.
        /// Com <paramref name="status"/> informado, traz só os pedidos com aquele status.
        /// </summary>
        public DataTable GetPurchaseOrders(DateTime startDate, DateTime endDate, string? status = null)
        {
            const string sql = @"SELECT po.purchase_order_id AS 'Pedido',
                                       po.order_date        AS 'Data',
                                       COALESCE(s.trade_name, s.legal_name) AS 'Fornecedor',
                                       u.full_name          AS 'Solicitante',
                                       po.total_value       AS 'Total',
                                       po.status            AS 'Status',
                                       po.receive_date      AS 'Recebido em',
                                       po.observation       AS 'Observação'
                                FROM purchase_orders po
                                JOIN suppliers s ON s.supplier_id = po.supplier_id
                                JOIN users u     ON u.user_id = po.user_id
                                WHERE po.order_date >= @start AND po.order_date < @end
                                  AND (@status IS NULL OR po.status = @status)
                                ORDER BY po.order_date DESC";
            return Query(sql, cmd =>
            {
                AddPeriod(cmd, startDate, endDate);
                cmd.Parameters.AddWithValue("@status", (object?)status ?? DBNull.Value);
            });
        }

        /// <summary>
        /// Itens de um pedido de compra com o nome do produto.
        /// </summary>
        public DataTable GetPurchaseOrderItemsDetail(int purchaseOrderId)
        {
            const string sql = @"SELECT p.name         AS 'Produto',
                                       poi.quantity   AS 'Qtd',
                                       poi.unit_cost  AS 'Custo unit.',
                                       poi.subtotal   AS 'Subtotal'
                                FROM purchase_order_items poi
                                JOIN products p ON p.product_id = poi.product_id
                                WHERE poi.purchase_order_id = @id
                                ORDER BY p.name";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@id", purchaseOrderId));
        }

        /// <summary>
        /// Números do dashboard: vendas de hoje, faturamento do mês, produtos com estoque baixo
        /// e pedidos de compra em aberto. Retorna uma tabela com uma única linha.
        /// </summary>
        public DataTable GetDashboardSummary()
        {
            const string sql = @"SELECT
                    (SELECT COUNT(*) FROM sales
                      WHERE status = 'COMPLETED' AND DATE(sale_date) = CURDATE())                AS sales_today,
                    (SELECT COALESCE(SUM(total_value), 0) FROM sales
                      WHERE status = 'COMPLETED' AND DATE(sale_date) = CURDATE())                AS revenue_today,
                    (SELECT COALESCE(SUM(total_value), 0) FROM sales
                      WHERE status = 'COMPLETED'
                        AND sale_date >= DATE_FORMAT(CURDATE(), '%Y-%m-01'))                     AS revenue_month,
                    (SELECT COUNT(*) FROM inventory i JOIN products p ON p.product_id = i.product_id
                      WHERE p.is_active = TRUE AND i.quantity <= i.min_stock)                    AS low_stock_count,
                    (SELECT COUNT(*) FROM purchase_orders WHERE status = 'OPEN')                 AS open_orders,
                    (SELECT COUNT(*) FROM customers WHERE is_active = TRUE)                      AS active_customers";
            return Query(sql);
        }
    }
}
