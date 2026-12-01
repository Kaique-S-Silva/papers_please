using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Cadastros
{
    /// <summary>
    /// Cadastro de produtos.
    /// Botões, busca, grade e fluxo vêm de <see cref="FrmCadastroBase"/>;
    /// </summary>
    public partial class FrmProdutos : FrmCadastroBase
    {
        private readonly ProductDAO _dao = new();
        private readonly InventoryDAO _inventoryDao = new();

        private const int EstoqueMinimoPadrao = 5;

        public FrmProdutos()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!EmModoDesign)
                CarregarCategorias();

            base.OnLoad(e);
        }

        /// <summary>
        /// Preenche o combo de categorias. Carrega também as inativas para que um produto
        /// antigo, de categoria desativada, continue mostrando a categoria dele ao ser editado.
        /// </summary>
        private void CarregarCategorias()
        {
            try
            {
                cboCategoria.DisplayMember = nameof(Category.Name);
                cboCategoria.ValueMember = nameof(Category.CategoryId);
                cboCategoria.DataSource = new CategoryDAO().GetAllCategories();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                Mensagens.Erro("Erro ao carregar as categorias:\n" + ex.Message);
            }
        }

        protected override Control? CampoInicial => txtNome;

        protected override object CarregarRegistros(string busca, bool incluirInativos) =>
            _dao.SearchProducts(busca, onlyActive: !incluirInativos);

        protected override void ConfigurarColunas()
        {
            ConfigurarColuna(nameof(Product.ProductId), "Código", peso: 15);
            ConfigurarColuna(nameof(Product.Name), "Nome", peso: 60);
            ConfigurarColuna(nameof(Product.CategoryName), "Categoria", peso: 30);
            ConfigurarColuna(nameof(Product.Brand), "Marca", peso: 25);
            ConfigurarColuna(nameof(Product.BarCode), "Cód. barras", peso: 28);
            ConfigurarColuna(nameof(Product.Unit), "Un.", peso: 10);
            ConfigurarColuna(nameof(Product.CostPrice), "Custo", peso: 18, formato: "C2");
            ConfigurarColuna(nameof(Product.SalePrice), "Venda", peso: 18, formato: "C2");
            ConfigurarColuna(nameof(Product.IsActive), "Ativo", peso: 10);
            OcultarColunas(nameof(Product.CategoryId), nameof(Product.Description));
        }

        protected override void PreencherCampos(object registro)
        {
            var produto = (Product)registro;
            txtId.Text = produto.ProductId.ToString();
            txtNome.Text = produto.Name;
            cboCategoria.SelectedValue = produto.CategoryId;
            cboUnidade.SelectedItem = produto.Unit;
            txtCodigoBarras.Text = produto.BarCode ?? string.Empty;
            txtMarca.Text = produto.Brand ?? string.Empty;
            nudPrecoCusto.Value = produto.CostPrice;
            nudPrecoVenda.Value = produto.SalePrice;
            txtDescricao.Text = produto.Description ?? string.Empty;
            chkAtivo.Checked = produto.IsActive;

            var estoque = _inventoryDao.GetInventoryByProductId(produto.ProductId);
            nudEstoqueMin.Value = estoque?.MinStock ?? EstoqueMinimoPadrao;
            txtLocalizacao.Text = estoque?.Location ?? string.Empty;
        }

        protected override void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            LimparSelecao(cboCategoria);   // obriga o usuário a escolher
            cboUnidade.SelectedItem = "UN";
            txtCodigoBarras.Clear();
            txtMarca.Clear();
            nudPrecoCusto.Value = 0;
            nudPrecoVenda.Value = 0;
            nudEstoqueMin.Value = EstoqueMinimoPadrao;
            txtLocalizacao.Clear();
            txtDescricao.Clear();
            chkAtivo.Checked = true;
        }

        protected override bool ValidarCampos()
        {
            if (!ValidarObrigatorio(txtNome, "Nome") ||
                !ValidarSelecao(cboCategoria, "Categoria") ||
                !ValidarSelecao(cboUnidade, "Unidade"))
                return false;

            if (nudPrecoVenda.Value <= 0)
                return Invalido(nudPrecoVenda, "Informe o preço de venda.");

            // Não é erro, mas provavelmente é engano de digitação.
            if (nudPrecoVenda.Value < nudPrecoCusto.Value &&
                !Mensagens.Confirmar("O preço de venda está abaixo do preço de custo.\nDeseja salvar mesmo assim?"))
            {
                nudPrecoVenda.Focus();
                return false;
            }

            return true;
        }

        protected override void SalvarRegistro()
        {
            var produto = new Product
            {
                ProductId = (RegistroSelecionado as Product)?.ProductId ?? 0,
                Name = txtNome.Text.Trim(),
                CategoryId = (int)cboCategoria.SelectedValue!,   
                Unit = (string)cboUnidade.SelectedItem!,
                BarCode = TextoOuNulo(txtCodigoBarras),
                Brand = TextoOuNulo(txtMarca),
                CostPrice = nudPrecoCusto.Value,
                SalePrice = nudPrecoVenda.Value,
                Description = TextoOuNulo(txtDescricao),
                IsActive = chkAtivo.Checked
            };
            int estoqueMinimo = (int)nudEstoqueMin.Value;
            string? localizacao = TextoOuNulo(txtLocalizacao);

            if (ModoInclusao)
            {
                _dao.InsertProduct(produto, estoqueMinimo, localizacao);
            }
            else
            {
                _dao.UpdateProduct(produto);
                _inventoryDao.UpdateInventorySettings(produto.ProductId, estoqueMinimo, localizacao);
            }
        }

        protected override void ExcluirRegistro(object registro) =>
            _dao.SetProductActive(((Product)registro).ProductId, false);

        protected override string DescreverRegistro(object registro) =>
            $"o produto \"{((Product)registro).Name}\"";
    }
}
