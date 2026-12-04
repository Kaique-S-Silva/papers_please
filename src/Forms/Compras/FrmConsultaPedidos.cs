using System.Data;
using MySql.Data.MySqlClient;
using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Compras
{
    /// <summary>
    /// Consulta de pedidos de compra por período e status, com os itens do pedido selecionado.
    /// Um pedido em aberto pode ser recebido (dá entrada no estoque, na mesma transação)
    /// ou cancelado (não mexe no estoque).
    /// </summary>
    public partial class FrmConsultaPedidos : FrmBase
    {
        private readonly ReportDAO _reportDao = new();
        private readonly PurchaseOrderDAO _pedidoDao = new();

        /// <summary>Evita carregar itens enquanto a grade de pedidos está sendo recarregada.</summary>
        private bool _carregando;

        public FrmConsultaPedidos()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (EmModoDesign)
                return;

            // Padrão: últimos 90 dias, todos os status.
            dtpInicio.Value = DateTime.Today.AddDays(-90);
            dtpFim.Value = DateTime.Today;

            var status = new List<Opcao<string?>> { new(null, "Todos") };
            status.AddRange(Rotulos.StatusPedido.Select(s => new Opcao<string?>(s.Key, s.Value)));
            cboStatus.DisplayMember = nameof(Opcao<string?>.Texto);
            cboStatus.ValueMember = nameof(Opcao<string?>.Valor);
            cboStatus.DataSource = status;

            Grade.Traduzir(dgvPedidos, "Status", Rotulos.StatusPedido);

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
                var pedidos = _reportDao.GetPurchaseOrders(dtpInicio.Value, dtpFim.Value, cboStatus.SelectedValue as string);
                dgvPedidos.DataSource = pedidos;
                Grade.MostrarColunas(dgvPedidos,
                    new ColunaGrade("Pedido", "Nº", 8),
                    new ColunaGrade("Data", "Data", 16, "dd/MM/yyyy HH:mm"),
                    new ColunaGrade("Fornecedor", "Fornecedor", 28),
                    new ColunaGrade("Solicitante", "Solicitante", 20),
                    new ColunaGrade("Total", "Total", 14, "C2"),
                    new ColunaGrade("Status", "Status", 12),
                    new ColunaGrade("Recebido em", "Recebido em", 16, "dd/MM/yyyy HH:mm"),
                    new ColunaGrade("Observação", "Observação", 30));
                dgvPedidos.ClearSelection();
                dgvPedidos.CurrentCell = null;

                var linhas = pedidos.AsEnumerable().ToList();
                cardQuantidade.Valor = linhas.Count(r => r.Field<string>("Status") == nameof(PurchaseOrderStatus.OPEN)).ToString();
                cardTotal.Valor = linhas
                    .Where(r => r.Field<string>("Status") == nameof(PurchaseOrderStatus.RECEIVED))
                    .Sum(r => r.Field<decimal>("Total")).ToString("C2");
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao consultar os pedidos:\n" + ex.Message);
            }
            finally
            {
                _carregando = false;
            }

            MostrarItens(null);
        }

        /// <summary>Linha do pedido selecionado (ou null).</summary>
        private DataRow? PedidoSelecionado =>
            dgvPedidos.SelectedRows.Count > 0 ? (dgvPedidos.SelectedRows[0].DataBoundItem as DataRowView)?.Row : null;

        private void dgvPedidos_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_carregando)
                MostrarItens(PedidoSelecionado);
        }

        private void MostrarItens(DataRow? pedido)
        {
            bool emAberto = pedido != null && pedido.Field<string>("Status") == nameof(PurchaseOrderStatus.OPEN);
            btnReceber.Enabled = emAberto;
            btnCancelarPedido.Enabled = emAberto;

            if (pedido == null)
            {
                dgvItens.DataSource = null;
                grpItens.Text = "Itens do pedido selecionado";
                return;
            }

            try
            {
                int numero = Convert.ToInt32(pedido["Pedido"]);
                dgvItens.DataSource = _reportDao.GetPurchaseOrderItemsDetail(numero);
                Grade.MostrarColunas(dgvItens,
                    new ColunaGrade("Produto", "Produto", 55),
                    new ColunaGrade("Qtd", "Qtd", 12),
                    new ColunaGrade("Custo unit.", "Custo unit.", 16, "C2"),
                    new ColunaGrade("Subtotal", "Subtotal", 16, "C2"));
                grpItens.Text = $"Itens do pedido nº {numero}";
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao carregar os itens:\n" + ex.Message);
            }
        }

        private void btnReceber_Click(object? sender, EventArgs e)
        {
            var pedido = PedidoSelecionado;
            if (pedido == null)
                return;

            int numero = Convert.ToInt32(pedido["Pedido"]);
            if (!Mensagens.Confirmar($"Confirmar o recebimento do pedido nº {numero} ({pedido["Fornecedor"]})?\n\n" +
                                     "Todos os itens entram no estoque agora."))
                return;

            try
            {
                if (_pedidoDao.ReceivePurchaseOrder(numero, Session.CurrentUser!.UserId))
                    Mensagens.Sucesso($"Pedido nº {numero} recebido. O estoque foi atualizado.");
                else
                    Mensagens.Aviso("Este pedido não está mais em aberto.");

                Pesquisar();
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao receber o pedido (nada foi alterado):\n" + ex.Message);
            }
        }

        private void btnCancelarPedido_Click(object? sender, EventArgs e)
        {
            var pedido = PedidoSelecionado;
            if (pedido == null)
                return;

            int numero = Convert.ToInt32(pedido["Pedido"]);
            if (!Mensagens.Confirmar($"Cancelar o pedido nº {numero} ({pedido["Fornecedor"]})?\n\n" +
                                     "Esta operação não pode ser desfeita."))
                return;

            try
            {
                if (_pedidoDao.CancelPurchaseOrder(numero))
                    Mensagens.Sucesso($"Pedido nº {numero} cancelado.");
                else
                    Mensagens.Aviso("Este pedido não está mais em aberto.");

                Pesquisar();
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao cancelar o pedido:\n" + ex.Message);
            }
        }
    }
}
