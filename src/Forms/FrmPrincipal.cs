using MySql.Data.MySqlClient;
using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Forms.Cadastros;
using papers_please.src.Forms.Compras;
using papers_please.src.Forms.Estoque;
using papers_please.src.Forms.Relatorios;
using papers_please.src.Forms.Vendas;
using papers_please.src.Util;

namespace papers_please.src.Forms
{
    public partial class FrmPrincipal : FrmBase
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            var user = Session.CurrentUser!;
            lblUsuario.Text = $"Usuário: {user.FullName} ({user.Role})";
            lblData.Text = $"Data: {DateTime.Now.ToString("dd/MM/yyyy")}";

            // Cada perfil vê só os menus do seu trabalho; o administrador vê tudo.
            bool admin = user.Role == UserRole.ADMIN;
            usuáriosToolStripMenuItem.Visible = admin;
            promocoesToolStripMenuItem.Visible = admin;   // promoção mexe no preço de venda
            vendasToolStripMenuItem.Visible = admin || user.Role == UserRole.SALESPERSON;
            comprasToolStripMenuItem.Visible = admin || user.Role == UserRole.STOCK_CLERK;
            estoqueToolStripMenuItem.Visible = admin || user.Role == UserRole.STOCK_CLERK;
            relatoriosToolStripMenuItem.Visible = admin;
        }

        private void FrmPrincipal_Activated(object sender, EventArgs e)
        {
            CarregarDashboard();
        }

        /// <summary>
        /// Carrega os dados do painel de controle (dashboard) da aplicação, incluindo vendas, faturamento, estoque baixo e pedidos abertos.
        /// </summary>
        private void CarregarDashboard()
        {
            try
            {
                var dao = new ReportDAO();
                var row = dao.GetDashboardSummary().Rows[0];

                int estoqueBaixo = Convert.ToInt32(row["low_stock_count"]);

                cardVendasHoje.Valor = row["sales_today"].ToString() ?? "0";
                cardFatHoje.Valor = Convert.ToDecimal(row["revenue_today"]).ToString("C");
                cardFatMes.Valor = Convert.ToDecimal(row["revenue_month"]).ToString("C");
                cardEstoqueBaixo.Valor = estoqueBaixo.ToString();
                cardEstoqueBaixo.EmAlerta = estoqueBaixo > 0;
                cardPedidos.Valor = row["open_orders"].ToString() ?? "0";

                dgvEstoqueBaixo.DataSource = dao.GetLowStockReport();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro ao carregar o painel:\n" + ex.Message, "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Abre a tela pedida. Se ela já estiver aberta, só traz para frente
        /// (evita duas janelas do mesmo cadastro editando o mesmo registro).
        /// </summary>
        private static void AbrirTela<T>() where T : Form, new()
        {
            var aberta = Application.OpenForms.OfType<T>().FirstOrDefault();
            if (aberta != null)
            {
                if (aberta.WindowState == FormWindowState.Minimized)
                    aberta.WindowState = FormWindowState.Normal;
                aberta.Activate();
                return;
            }

            new T().Show();
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmCategorias>();

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmProdutos>();

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmClientes>();

        private void fornecedoresToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmFornecedores>();

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmUsuarios>();

        private void promocoesToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmPromocoes>();

        private void novaVendaToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmVenda>();

        private void consultarVendasToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmConsultaVendas>();

        private void novoPedidoToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmPedidoCompra>();

        private void consultarPedidosToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmConsultaPedidos>();

        private void estoqueToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmEstoque>();

        private void relatoriosToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<FrmRelatorios>();

        private void sairToolStripMenuItem_Click(object sender, EventArgs e) => Close();
    }
}
