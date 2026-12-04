using MySql.Data.MySqlClient;
using papers_please.src.Model;
using papers_please.src.Conexao;
using papers_please.src.Util;

namespace papers_please.src.DAO
{
    /// <summary>
    /// Acesso a dados das tabelas special_offers e special_offer_products (N:N promoção x produto).
    /// </summary>
    public class SpecialOfferDAO
    {
        private const string BaseSql = @"SELECT special_offer_id, name, description, start_date, end_date, is_active
                                FROM special_offers";

        /// <summary>
        /// Converte a linha atual do MySqlDataReader em um objeto SpecialOffer.
        /// </summary>
        private static SpecialOffer MapSpecialOffer(MySqlDataReader reader)
        {
            return new SpecialOffer
            {
                SpecialOfferId = reader.GetInt32("special_offer_id"),
                Name = reader.GetString("name"),
                Description = reader.GetStringOrNull("description"),
                StartDate = reader.GetDateTime("start_date"),
                EndDate = reader.GetDateTime("end_date"),
                IsActive = reader.GetBoolean("is_active")
            };
        }

        /// <summary>
        /// Executa um SELECT e devolve a lista de promoções.
        /// </summary>
        private static List<SpecialOffer> Query(string sql, Action<MySqlCommand>? addParameters = null)
        {
            var offers = new List<SpecialOffer>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                addParameters?.Invoke(cmd);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        offers.Add(MapSpecialOffer(reader));
                    }
                }
            }
            return offers;
        }

        /// <summary>
        /// Retorna todas as promoções, das mais recentes para as mais antigas.
        /// </summary>
        public List<SpecialOffer> GetAllSpecialOffers()
        {
            return Query(BaseSql + " ORDER BY start_date DESC");
        }

        /// <summary>
        /// Pesquisa promoções pelo nome ou descrição (usado pela tela de cadastro).
        /// </summary>
        public List<SpecialOffer> SearchSpecialOffers(string? text, bool includeInactive = true)
        {
            // Os parênteses garantem que o filtro de ativos valha para todas as condições do OR.
            string sql = BaseSql + " WHERE (name LIKE @text OR description LIKE @text)";
            sql += includeInactive ? "" : " AND is_active = TRUE";
            sql += " ORDER BY start_date DESC, name ASC";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@text", $"%{text?.Trim()}%"));
        }

        /// <summary>
        /// Retorna as promoções ativas e vigentes hoje.
        /// </summary>
        public List<SpecialOffer> GetCurrentSpecialOffers()
        {
            const string sql = BaseSql + @" WHERE is_active = TRUE AND CURDATE() BETWEEN start_date AND end_date
                                ORDER BY end_date ASC";
            return Query(sql);
        }

        /// <summary>
        /// Retorna uma promoção pelo ID ou null se não existir.
        /// </summary>
        public SpecialOffer? GetSpecialOfferById(int specialOfferId)
        {
            const string sql = BaseSql + " WHERE special_offer_id = @id";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@id", specialOfferId)).FirstOrDefault();
        }

        /// <summary>
        /// Insere uma nova promoção e retorna o ID gerado.
        /// </summary>
        public int InsertSpecialOffer(SpecialOffer offer)
        {
            const string sql = @"INSERT INTO special_offers (name, description, start_date, end_date, is_active)
                                VALUES (@name, @description, @startDate, @endDate, @isActive)";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, offer);
                connection.Open();
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }

        /// <summary>
        /// Atualiza uma promoção existente. Retorna true se alguma linha foi alterada.
        /// </summary>
        public bool UpdateSpecialOffer(SpecialOffer offer)
        {
            const string sql = @"UPDATE special_offers
                                SET name = @name, description = @description, start_date = @startDate,
                                    end_date = @endDate, is_active = @isActive
                                WHERE special_offer_id = @id";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                AddParameters(cmd, offer);
                cmd.Parameters.AddWithValue("@id", offer.SpecialOfferId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Ativa ou desativa uma promoção.
        /// </summary>
        public bool SetSpecialOfferActive(int specialOfferId, bool isActive)
        {
            const string sql = "UPDATE special_offers SET is_active = @isActive WHERE special_offer_id = @id";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@isActive", isActive);
                cmd.Parameters.AddWithValue("@id", specialOfferId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Apaga uma promoção (os produtos vinculados são removidos em cascata).
        /// </summary>
        public bool DeleteSpecialOffer(int specialOfferId)
        {
            const string sql = "DELETE FROM special_offers WHERE special_offer_id = @id";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@id", specialOfferId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static void AddParameters(MySqlCommand cmd, SpecialOffer offer)
        {
            cmd.Parameters.AddWithValue("@name", offer.Name);
            cmd.Parameters.AddWithValue("@description", offer.Description.ToDbValue());
            cmd.Parameters.AddWithValue("@startDate", offer.StartDate.Date);
            cmd.Parameters.AddWithValue("@endDate", offer.EndDate.Date);
            cmd.Parameters.AddWithValue("@isActive", offer.IsActive);
        }

        // ------------------------------------------------------------------
        // Produtos da promoção (special_offer_products)
        // ------------------------------------------------------------------

        /// <summary>
        /// Retorna os produtos de uma promoção com o percentual de desconto,
        /// o nome e o preço de venda atual de cada produto.
        /// </summary>
        public List<SpecialOfferProduct> GetOfferProducts(int specialOfferId)
        {
            const string sql = @"SELECT sop.special_offer_id, sop.product_id, sop.discount_percent,
                                       p.name AS product_name, p.sale_price
                                FROM special_offer_products sop
                                JOIN products p ON p.product_id = sop.product_id
                                WHERE sop.special_offer_id = @id
                                ORDER BY p.name";
            var list = new List<SpecialOfferProduct>();
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@id", specialOfferId);
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SpecialOfferProduct
                        {
                            SpecialOfferId = reader.GetInt32("special_offer_id"),
                            ProductId = reader.GetInt32("product_id"),
                            DiscountPercentage = reader.GetDecimal("discount_percent"),
                            ProductName = reader.GetString("product_name"),
                            ProductSalePrice = reader.GetDecimal("sale_price")
                        });
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Adiciona um produto à promoção ou, se já estiver nela, atualiza o desconto.
        /// </summary>
        public void SaveOfferProduct(SpecialOfferProduct item)
        {
            const string sql = @"INSERT INTO special_offer_products (special_offer_id, product_id, discount_percent)
                                VALUES (@offerId, @productId, @discount)
                                ON DUPLICATE KEY UPDATE discount_percent = @discount";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@offerId", item.SpecialOfferId);
                cmd.Parameters.AddWithValue("@productId", item.ProductId);
                cmd.Parameters.AddWithValue("@discount", item.DiscountPercentage);
                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Remove um produto da promoção.
        /// </summary>
        public bool RemoveOfferProduct(int specialOfferId, int productId)
        {
            const string sql = @"DELETE FROM special_offer_products
                                WHERE special_offer_id = @offerId AND product_id = @productId";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@offerId", specialOfferId);
                cmd.Parameters.AddWithValue("@productId", productId);
                connection.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Retorna o maior percentual de desconto vigente hoje para o produto (0 se não houver promoção).
        /// Usado na tela de venda para calcular o preço com desconto.
        /// </summary>
        public decimal GetCurrentDiscountPercent(int productId)
        {
            const string sql = @"SELECT COALESCE(MAX(sop.discount_percent), 0)
                                FROM special_offer_products sop
                                JOIN special_offers so ON so.special_offer_id = sop.special_offer_id
                                WHERE sop.product_id = @productId
                                  AND so.is_active = TRUE
                                  AND CURDATE() BETWEEN so.start_date AND so.end_date";
            using (var connection = DBConnection.GetConnection())
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@productId", productId);
                connection.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
    }
}
