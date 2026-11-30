using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados das tabelas sales e sale_items.
    /// A venda é gravada em uma transação: venda + itens + baixa de estoque + movimentações.
    /// Se qualquer passo falhar, nada é gravado.
    /// </summary>
    public class SaleDAO
    {
        private const string BaseSql = @"SELECT sale_id, customer_id, user_id, sale_date, subtotal, discount,
                                       total_value, payment_method, status
                                FROM sales";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto Sale.
        /// </summary>
        private static Sale MapSale(MySqlDataReader reader)
        {
            return new Sale
            {
                SaleId = reader.GetInt32("sale_id"),
                CustomerId = reader.GetInt32OrNull("customer_id"),
                UserId = reader.GetInt32("user_id"),
                SaleDate = reader.GetDateTime("sale_date"),
                Subtotal = reader.GetDecimal("subtotal"),
                Discount = reader.GetDecimal("discount"),
                TotalValue = reader.GetDecimal("total_value"),
                PaymentMethod = Enum.Parse<PaymentMethod>(reader.GetString("payment_method")),
                Status = Enum.Parse<SaleStatus>(reader.GetString("status"))
            };
        }

        private static List<Sale> Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var sales = new List<Sale>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sales.Add(MapSale(reader));
                    }
                }
            }
            return sales;
        }

        /// <summary>
        /// Retorna as vendas mais recentes (por padrão, as 100 últimas).
        /// Use GetSalesByPeriod para consultar períodos maiores.
        /// </summary>
        public List<Sale> GetRecentSales(int limit = 100)
        {
            const string sql = BaseSql + " ORDER BY sale_date DESC LIMIT @limit";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@limit", limit));
        }

        /// <summary>
        /// Retorna as vendas de um período (datas inclusivas).
        /// </summary>
        public List<Sale> GetSalesByPeriod(DateTime startDate, DateTime endDate)
        {
            const string sql = BaseSql + @" WHERE sale_date >= @start AND sale_date < @end
                                ORDER BY sale_date DESC";
            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@start", startDate.Date);
                cmd.Parameters.AddWithValue("@end", endDate.Date.AddDays(1));
            });
        }

        /// <summary>
        /// Retorna as vendas de um cliente.
        /// Limitado em 100 para não sobrecarregar a tela.
        /// </summary>
        public List<Sale> GetSalesByCustomer(int customerId, int limit = 100)
        {
            const string sql = BaseSql + " WHERE customer_id = @customerId ORDER BY sale_date DESC limit @limit";
            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@limit", limit);
            });
        }

        /// <summary>
        /// Retorna uma venda pelo ID ou null se não existir.
        /// </summary>
        public Sale? GetSaleById(int saleId)
        {
            const string sql = BaseSql + " WHERE sale_id = @saleId";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@saleId", saleId)).FirstOrDefault();
        }

        /// <summary>
        /// Retorna os itens de uma venda.
        /// </summary>
        public List<SaleItem> GetSaleItems(int saleId)
        {
            const string sql = @"SELECT sale_id, product_id, quantity, unit_price, discount, subtotal
                                FROM sale_items
                                WHERE sale_id = @saleId";
            var items = new List<SaleItem>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@saleId", saleId);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new SaleItem
                        {
                            SaleId = reader.GetInt32("sale_id"),
                            ProductId = reader.GetInt32("product_id"),
                            Quantity = reader.GetInt32("quantity"),
                            UnitPrice = reader.GetDecimal("unit_price"),
                            Discount = reader.GetDecimal("discount"),
                            Subtotal = reader.GetDecimal("subtotal")
                        });
                    }
                }
            }
            return items;
        }

        /// <summary>
        /// Calcula os subtotais dos itens e o subtotal/total da venda.
        /// Subtotal do item = quantidade x preço unitário - desconto do item.
        /// </summary>
        public static void CalculateTotals(Sale sale, List<SaleItem> items)
        {
            foreach (var item in items)
            {
                item.Subtotal = item.Quantity * item.UnitPrice - item.Discount;
            }
            sale.Subtotal = items.Sum(i => i.Subtotal);
            sale.TotalValue = sale.Subtotal - sale.Discount;
        }

        /// <summary>
        /// Grava a venda completa em uma transação:
        /// 1) calcula os totais; 2) insere a venda; 3) insere os itens;
        /// 4) baixa o estoque e registra a movimentação (EXIT / SALE) de cada item.
        /// Retorna o ID da venda. Lança InvalidOperationException se faltar estoque
        /// ou ArgumentException se os dados forem inválidos; nesses casos nada é gravado.
        /// </summary>
        public int CreateSale(Sale sale, List<SaleItem> items)
        {
            ValidateSale(sale, items);
            CalculateTotals(sale, items);

            const string sqlSale = @"INSERT INTO sales (customer_id, user_id, sale_date, subtotal, discount, total_value, payment_method, status)
                                VALUES (@customerId, @userId, @saleDate, @subtotal, @discount, @totalValue, @paymentMethod, @status)";
            const string sqlItem = @"INSERT INTO sale_items (sale_id, product_id, quantity, unit_price, discount, subtotal)
                                VALUES (@saleId, @productId, @quantity, @unitPrice, @discount, @subtotal)";

            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new MySqlCommand(sqlSale, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@customerId", sale.CustomerId.ToDbValue());
                            cmd.Parameters.AddWithValue("@userId", sale.UserId);
                            cmd.Parameters.AddWithValue("@saleDate", sale.SaleDate);
                            cmd.Parameters.AddWithValue("@subtotal", sale.Subtotal);
                            cmd.Parameters.AddWithValue("@discount", sale.Discount);
                            cmd.Parameters.AddWithValue("@totalValue", sale.TotalValue);
                            cmd.Parameters.AddWithValue("@paymentMethod", sale.PaymentMethod.ToString());
                            cmd.Parameters.AddWithValue("@status", SaleStatus.COMPLETED.ToString());
                            cmd.ExecuteNonQuery();
                            sale.SaleId = (int)cmd.LastInsertedId;
                        }

                        foreach (var item in items)
                        {
                            item.SaleId = sale.SaleId;
                            using (var cmd = new MySqlCommand(sqlItem, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@saleId", item.SaleId);
                                cmd.Parameters.AddWithValue("@productId", item.ProductId);
                                cmd.Parameters.AddWithValue("@quantity", item.Quantity);
                                cmd.Parameters.AddWithValue("@unitPrice", item.UnitPrice);
                                cmd.Parameters.AddWithValue("@discount", item.Discount);
                                cmd.Parameters.AddWithValue("@subtotal", item.Subtotal);
                                cmd.ExecuteNonQuery();
                            }

                            InventoryDAO.ApplyMovement(connection, transaction, new InventoryMovement
                            {
                                ProductId = item.ProductId,
                                UserId = sale.UserId,
                                MovementType = InventoryMovementType.EXIT,
                                Quantity = item.Quantity,
                                Reason = ReasonForMovement.SALE,
                                SaleId = sale.SaleId
                            });
                        }

                        transaction.Commit();
                        sale.Status = SaleStatus.COMPLETED;
                        return sale.SaleId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        sale.SaleId = 0;
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Cancela uma venda concluída em uma transação: muda o status para CANCELED
        /// e devolve os itens ao estoque (movimentação ENTRY / RETURN).
        /// Retorna false se a venda não existir ou já estiver cancelada.
        /// </summary>
        public bool CancelSale(int saleId, int userId)
        {
            var items = GetSaleItems(saleId);

            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Só cancela se ainda estiver COMPLETED (evita devolver o estoque duas vezes).
                        using (var cmd = new MySqlCommand(
                            "UPDATE sales SET status = 'CANCELED' WHERE sale_id = @saleId AND status = 'COMPLETED'",
                            connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@saleId", saleId);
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
                                Reason = ReasonForMovement.RETURN,
                                SaleId = saleId,
                                Observation = "Cancelamento da venda " + saleId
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

        private static void ValidateSale(Sale sale, List<SaleItem> items)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("A venda precisa ter pelo menos um item.");
            if (items.Select(i => i.ProductId).Distinct().Count() != items.Count)
                throw new ArgumentException("O mesmo produto aparece mais de uma vez na venda; some as quantidades em um único item.");
            if (items.Any(i => i.Quantity <= 0))
                throw new ArgumentException("A quantidade de cada item deve ser maior que zero.");
            if (items.Any(i => i.UnitPrice < 0 || i.Discount < 0 || i.Discount > i.Quantity * i.UnitPrice))
                throw new ArgumentException("Preço ou desconto de item inválido.");
            if (sale.Discount < 0 || sale.Discount > items.Sum(i => i.Quantity * i.UnitPrice - i.Discount))
                throw new ArgumentException("O desconto da venda é inválido.");
        }
    }
}
