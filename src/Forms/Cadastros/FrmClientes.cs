using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Cadastros
{
    /// <summary>
    /// Cadastro de clientes.
    /// Botões, busca, grade e fluxo vêm de <see cref="FrmCadastroBase"/>;
    /// </summary>
    public partial class FrmClientes : FrmCadastroBase
    {
        private readonly CustomerDAO _dao = new();

        public FrmClientes()
        {
            InitializeComponent();
        }

        protected override Control? CampoInicial => txtNome;

        protected override object CarregarRegistros(string busca, bool incluirInativos) =>
            _dao.SearchCustomers(busca, incluirInativos);

        protected override void ConfigurarColunas()
        {
            ConfigurarColuna(nameof(Customer.CustomerId), "Código", peso: 15);
            ConfigurarColuna(nameof(Customer.FullName), "Nome", peso: 60);
            ConfigurarColuna(nameof(Customer.CPF), "CPF", peso: 25);
            ConfigurarColuna(nameof(Customer.Phone), "Telefone", peso: 28);
            ConfigurarColuna(nameof(Customer.Email), "E-mail", peso: 50);
            ConfigurarColuna(nameof(Customer.City), "Cidade", peso: 30);
            ConfigurarColuna(nameof(Customer.UF), "UF", peso: 8);
            ConfigurarColuna(nameof(Customer.IsActive), "Ativo", peso: 10);
            OcultarColunas(nameof(Customer.Address), nameof(Customer.CEP), nameof(Customer.CreatedAt));
        }

        protected override void PreencherCampos(object registro)
        {
            var cliente = (Customer)registro;
            txtId.Text = cliente.CustomerId.ToString();
            txtNome.Text = cliente.FullName;
            txtCpf.Text = cliente.CPF ?? string.Empty;
            txtTelefone.Text = cliente.Phone ?? string.Empty;
            txtEmail.Text = cliente.Email ?? string.Empty;
            txtEndereco.Text = cliente.Address ?? string.Empty;
            txtCidade.Text = cliente.City ?? string.Empty;
            cboUf.SelectedItem = cliente.UF;
            txtCep.Text = cliente.CEP ?? string.Empty;
            chkAtivo.Checked = cliente.IsActive;
        }

        protected override void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtCpf.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();
            txtCidade.Clear();
            LimparSelecao(cboUf);
            txtCep.Clear();
            chkAtivo.Checked = true;
        }

        protected override bool ValidarCampos()
        {
            if (!ValidarObrigatorio(txtNome, "Nome"))
                return false;

            if (!string.IsNullOrWhiteSpace(txtCpf.Text) && !Validador.CpfValido(txtCpf.Text))
                return Invalido(txtCpf, "CPF inválido. Informe os 11 dígitos.");

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !Validador.EmailValido(txtEmail.Text))
                return Invalido(txtEmail, "E-mail inválido. Ex.: nome@dominio.com");

            if (!string.IsNullOrWhiteSpace(txtCep.Text) && !Validador.CepValido(txtCep.Text))
                return Invalido(txtCep, "CEP inválido. Informe os 8 dígitos.");

            return true;
        }

        protected override void SalvarRegistro()
        {
            var cliente = new Customer
            {
                CustomerId = (RegistroSelecionado as Customer)?.CustomerId ?? 0,
                FullName = txtNome.Text.Trim(),
                CPF = DigitosOuNulo(txtCpf),
                Phone = TextoOuNulo(txtTelefone),
                Email = TextoOuNulo(txtEmail),
                Address = TextoOuNulo(txtEndereco),
                City = TextoOuNulo(txtCidade),
                UF = cboUf.SelectedItem as string,
                CEP = DigitosOuNulo(txtCep),
                IsActive = chkAtivo.Checked
            };

            if (ModoInclusao)
                _dao.InsertCustomer(cliente);
            else
                _dao.UpdateCustomer(cliente);
        }

        protected override void ExcluirRegistro(object registro) =>
            _dao.SetCustomerActive(((Customer)registro).CustomerId, false);

        protected override string DescreverRegistro(object registro) =>
            $"o cliente \"{((Customer)registro).FullName}\"";
    }
}
