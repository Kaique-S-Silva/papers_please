using System.Data;
using MySql.Data.MySqlClient;
using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Vendas
{
    /// <summary>
    /// Consulta de vendas por período, com os itens da venda selecionada.
    /// O administrador pode cancelar uma venda concluída: o <see cref="SaleDAO.CancelSale"/>
    /// muda o status e devolve os itens ao estoque na mesma transação.
    /// </summary>
    public partial class FrmConsultaVendas : FrmBase
    {
        private readonly ReportDAO _reportDao = new();
        private readonly SaleDAO _saleDao = new();

        /// <summary>Evita carregar itens enquanto a grade de vendas está sendo recarregada.</summary>
        private bool _carregando;

        public FrmConsultaVendas()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (EmModoDesign)
                return;

            // Padrão: do primeiro dia do mês até hoje.
            dtpInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFim.Value = DateTime.Today;

            Grade.Traduzir(dgvVendas, "Pagamento", Rotulos.FormaPagamento);
            Grade.Traduzir(dgvVendas, "Status", Rotulos.StatusVenda);

            Pesquisar();
        }

        private void btnPesquisar_Click(object? sender, EventArgs e) => Pesquisar();

        private void Pesquisar()
        {
            if (dtpInicio.Value.Date > dtpFim.Value.Date)
            {
                Invalido(dtpInicio, "A data inicial não pode ser depois da data final.");
                return;
            }

            try
            {
                _carregando = true;
                var vendas = _reportDao.GetSalesHistory(dtpInicio.Value, dtpFim.Value);
                dgvVendas.DataSource = vendas;
                Grade.MostrarColunas(dgvVendas,
                    new ColunaGrade("Venda", "Nº", 8),
                    new ColunaGrade("Data", "Data", 18, "dd/MM/yyyy HH:mm"),
                    new ColunaGrade("Cliente", "Cliente", 30),
                    new ColunaGrade("Vendedor", "Vendedor", 25),
                    new ColunaGrade("Subtotal", "Subtotal", 14, "C2"),
                    new ColunaGrade("Desconto", "Desconto", 12, "C2"),
                    new ColunaGrade("Total", "Total", 14, "C2"),
                    new ColunaGrade("Pagamento", "Pagamento", 12),
                    new ColunaGrade("Status", "Status", 12));
                dgvVendas.ClearSelection();
                dgvVendas.CurrentCell = null;

                // Os totais consideram só as vendas concluídas (canceladas não contam).
                var concluidas = vendas.AsEnumerable()
                    .Where(r => r.Field<string>("Status") == nameof(SaleStatus.COMPLETED)).ToList();
                cardQuantidade.Valor = concluidas.Count.ToString();
                cardTotal.Valor = concluidas.Sum(r => r.Field<decimal>("Total")).ToString("C2");
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao consultar as vendas:\n" + ex.Message);
            }
            finally
            {
                _carregando = false;
            }

            MostrarItens(null);
        }

        /// <summary>Linha da venda selecionada (ou null).</summary>
        private DataRow? VendaSelecionada =>
            dgvVendas.SelectedRows.Count > 0 ? (dgvVendas.SelectedRows[0].DataBoundItem as DataRowView)?.Row : null;

        private void dgvVendas_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_carregando)
                MostrarItens(VendaSelecionada);
        }

        private void MostrarItens(DataRow? venda)
        {
            btnCancelarVenda.Enabled = venda != null && venda.Field<string>("Status") == nameof(SaleStatus.COMPLETED);

            if (venda == null)
            {
                dgvItens.DataSource = null;
                grpItens.Text = "Itens da venda selecionada";
                return;
            }

            try
            {
                int numero = Convert.ToInt32(venda["Venda"]);
                dgvItens.DataSource = _reportDao.GetSaleItemsDetail(numero);
                Grade.MostrarColunas(dgvItens,
                    new ColunaGrade("Produto", "Produto", 50),
                    new ColunaGrade("Qtd", "Qtd", 10),
                    new ColunaGrade("Preço unit.", "Preço unit.", 15, "C2"),
                    new ColunaGrade("Desconto", "Desconto", 15, "C2"),
                    new ColunaGrade("Subtotal", "Subtotal", 15, "C2"));
                grpItens.Text = $"Itens da venda nº {numero}";
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao carregar os itens:\n" + ex.Message);
            }
        }

        private void btnCancelarVenda_Click(object? sender, EventArgs e)
        {
            var venda = VendaSelecionada;
            if (venda == null)
                return;

            if (Session.CurrentUser?.Role != UserRole.ADMIN)
            {
                Mensagens.Aviso("Somente o administrador pode cancelar vendas.");
                return;
            }

            int numero = Convert.ToInt32(venda["Venda"]);
            decimal total = venda.Field<decimal>("Total");
            if (!Mensagens.Confirmar($"Cancelar a venda nº {numero} ({total:C2})?\n\n" +
                                     "Os itens voltam para o estoque. Esta operação não pode ser desfeita."))
                return;

            try
            {
                if (_saleDao.CancelSale(numero, Session.CurrentUser.UserId))
                    Mensagens.Sucesso($"Venda nº {numero} cancelada. Os itens voltaram para o estoque.");
                else
                    Mensagens.Aviso("Esta venda já estava cancelada.");

                Pesquisar();
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao cancelar a venda (nada foi alterado):\n" + ex.Message);
            }
        }
    }
}
