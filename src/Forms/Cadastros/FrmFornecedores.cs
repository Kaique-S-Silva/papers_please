using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Cadastros
{
    /// <summary>
    /// Cadastro de fornecedores.
    /// Botões, busca, grade e fluxo vêm de <see cref="FrmCadastroBase"/>;
    /// </summary>
    public partial class FrmFornecedores : FrmCadastroBase
    {
        private readonly SupplierDAO _dao = new();

        public FrmFornecedores()
        {
            InitializeComponent();
        }

        protected override Control? CampoInicial => txtRazaoSocial;

        protected override object CarregarRegistros(string busca, bool incluirInativos) =>
            _dao.SearchSuppliers(busca, incluirInativos);

        protected override void ConfigurarColunas()
        {
            ConfigurarColuna(nameof(Supplier.SupplierId), "Código", peso: 15);
            ConfigurarColuna(nameof(Supplier.LegalName), "Razão social", peso: 60);
            ConfigurarColuna(nameof(Supplier.TradeName), "Nome fantasia", peso: 35);
            ConfigurarColuna(nameof(Supplier.CNPJ), "CNPJ", peso: 30);
            ConfigurarColuna(nameof(Supplier.Phone), "Telefone", peso: 28);
            ConfigurarColuna(nameof(Supplier.ContactName), "Contato", peso: 30);
            ConfigurarColuna(nameof(Supplier.IsActive), "Ativo", peso: 10);
            OcultarColunas(nameof(Supplier.Email), nameof(Supplier.Address), nameof(Supplier.CreatedAt));
        }

        protected override void PreencherCampos(object registro)
        {
            var fornecedor = (Supplier)registro;
            txtId.Text = fornecedor.SupplierId.ToString();
            txtRazaoSocial.Text = fornecedor.LegalName;
            txtCnpj.Text = fornecedor.CNPJ;
            txtNomeFantasia.Text = fornecedor.TradeName ?? string.Empty;
            txtContato.Text = fornecedor.ContactName ?? string.Empty;
            txtTelefone.Text = fornecedor.Phone ?? string.Empty;
            txtEmail.Text = fornecedor.Email ?? string.Empty;
            txtEndereco.Text = fornecedor.Address ?? string.Empty;
            chkAtivo.Checked = fornecedor.IsActive;
        }

        protected override void LimparCampos()
        {
            txtId.Clear();
            txtRazaoSocial.Clear();
            txtCnpj.Clear();
            txtNomeFantasia.Clear();
            txtContato.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();
            chkAtivo.Checked = true;
        }

        protected override bool ValidarCampos()
        {
            if (!ValidarObrigatorio(txtRazaoSocial, "Razão social") ||
                !ValidarObrigatorio(txtCnpj, "CNPJ"))
                return false;

            if (!Validador.CnpjValido(txtCnpj.Text))
                return Invalido(txtCnpj, "CNPJ inválido. Informe os 14 dígitos.");

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !Validador.EmailValido(txtEmail.Text))
                return Invalido(txtEmail, "E-mail inválido. Ex.: vendas@fornecedor.com");

            return true;
        }

        protected override void SalvarRegistro()
        {
            var fornecedor = new Supplier
            {
                SupplierId = (RegistroSelecionado as Supplier)?.SupplierId ?? 0,
                LegalName = txtRazaoSocial.Text.Trim(),
                CNPJ = Validador.SomenteDigitos(txtCnpj.Text),
                TradeName = TextoOuNulo(txtNomeFantasia),
                ContactName = TextoOuNulo(txtContato),
                Phone = TextoOuNulo(txtTelefone),
                Email = TextoOuNulo(txtEmail),
                Address = TextoOuNulo(txtEndereco),
                IsActive = chkAtivo.Checked
            };

            if (ModoInclusao)
                _dao.InsertSupplier(fornecedor);
            else
                _dao.UpdateSupplier(fornecedor);
        }

        protected override void ExcluirRegistro(object registro) =>
            _dao.SetSupplierActive(((Supplier)registro).SupplierId, false);

        protected override string DescreverRegistro(object registro) =>
            $"o fornecedor \"{((Supplier)registro).LegalName}\"";

        /// <summary>"Produtos..." só faz sentido para um fornecedor já gravado (precisa do ID).</summary>
        protected override void AtualizarBotoes()
        {
            base.AtualizarBotoes();
            btnProdutos.Enabled = !ModoInclusao;
        }

        private void btnProdutos_Click(object? sender, EventArgs e)
        {
            if (RegistroSelecionado is not Supplier fornecedor)
                return;

            using var tela = new FrmProdutosFornecedor(fornecedor);
            tela.ShowDialog(this);
        }
    }
}
