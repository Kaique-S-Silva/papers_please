using MySql.Data.MySqlClient;
using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Cadastros
{
    /// <summary>
    /// Produtos que um fornecedor fornece (tabela N:N supplier_products).
    /// Aberta pelo botão "Produtos..." do cadastro de fornecedores.
    /// </summary>
    /// <remarks>
    /// Não herda de <see cref="FrmCadastroBase"/>: lá cada registro tem um ID próprio e é excluído
    /// logicamente (is_active). Aqui a chave é o par fornecedor + produto e o vínculo é apagado de verdade,
    /// porque é só uma ligação entre dois cadastros (o histórico fica nos pedidos de compra).
    /// </remarks>
    public partial class FrmProdutosFornecedor : FrmBase
    {
        private readonly SupplierProductDAO _dao = new();
        private readonly Supplier _fornecedor;

        /// <summary>Vínculo selecionado na grade; null = incluindo um produto novo.</summary>
        private SupplierProduct? _selecionado;

        /// <summary>Evita reagir à seleção da grade enquanto ela está sendo recarregada.</summary>
        private bool _carregandoGrade;

        // Construtor sem parâmetros: obrigatório para o designer abrir a tela.
        public FrmProdutosFornecedor()
        {
            InitializeComponent();
            _fornecedor = new Supplier();
        }

        public FrmProdutosFornecedor(Supplier fornecedor) : this()
        {
            _fornecedor = fornecedor;
            Text = $"Produtos do fornecedor: {fornecedor.TradeName ?? fornecedor.LegalName}";
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (EmModoDesign)
                return;

            CarregarProdutos();
            AtualizarGrade();
            IniciarNovo();
        }

        /// <summary>
        /// Preenche o combo com todos os produtos (inclusive inativos, para que um vínculo
        /// antigo continue mostrando o produto dele ao ser selecionado).
        /// </summary>
        private void CarregarProdutos()
        {
            try
            {
                cboProduto.DisplayMember = nameof(Product.Name);
                cboProduto.ValueMember = nameof(Product.ProductId);
                cboProduto.DataSource = new ProductDAO().GetAllProducts();
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao carregar os produtos:\n" + ex.Message);
            }
        }

        private void AtualizarGrade()
        {
            try
            {
                _carregandoGrade = true;
                dgvProdutos.DataSource = _dao.GetBySupplier(_fornecedor.SupplierId);
                ConfigurarColunas();
                dgvProdutos.ClearSelection();
                dgvProdutos.CurrentCell = null;
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao carregar os produtos do fornecedor:\n" + ex.Message);
            }
            finally
            {
                _carregandoGrade = false;
            }
        }

        private void ConfigurarColunas()
        {
            var colunas = dgvProdutos.Columns;
            if (colunas.Count == 0)
                return;

            colunas[nameof(SupplierProduct.SupplierId)]!.Visible = false;
            colunas[nameof(SupplierProduct.ProductId)]!.Visible = false;

            var produto = colunas[nameof(SupplierProduct.ProductName)]!;
            produto.HeaderText = "Produto";
            produto.FillWeight = 60;
            produto.DisplayIndex = 0;

            var codigo = colunas[nameof(SupplierProduct.SupplierCode)]!;
            codigo.HeaderText = "Cód. no fornecedor";
            codigo.FillWeight = 25;
            codigo.DisplayIndex = 1;

            var custo = colunas[nameof(SupplierProduct.CostPrice)]!;
            custo.HeaderText = "Custo";
            custo.FillWeight = 18;
            custo.DisplayIndex = 2;
            custo.DefaultCellStyle.Format = "C2";
            custo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            var prazo = colunas[nameof(SupplierProduct.DeliveryDays)]!;
            prazo.HeaderText = "Prazo (dias)";
            prazo.FillWeight = 15;
            prazo.DisplayIndex = 3;
            prazo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>Volta para o modo de inclusão: sem seleção e campos limpos.</summary>
        private void IniciarNovo()
        {
            _selecionado = null;
            dgvProdutos.ClearSelection();

            // Duas vezes: em ComboBox com DataSource, o primeiro -1 pode voltar para o item 0.
            cboProduto.SelectedIndex = -1;
            cboProduto.SelectedIndex = -1;
            cboProduto.Enabled = true;   // na inclusão pode escolher o produto
            txtCodigoFornecedor.Clear();
            nudCusto.Value = 0;
            nudPrazo.Value = 0;
            btnRemover.Enabled = false;
            cboProduto.Focus();
        }

        private void dgvProdutos_SelectionChanged(object? sender, EventArgs e)
        {
            if (_carregandoGrade || dgvProdutos.SelectedRows.Count == 0)
                return;

            if (dgvProdutos.SelectedRows[0].DataBoundItem is not SupplierProduct vinculo)
                return;

            _selecionado = vinculo;
            cboProduto.SelectedValue = vinculo.ProductId;
            cboProduto.Enabled = false;   // o produto faz parte da chave: para trocar, remova e inclua de novo
            txtCodigoFornecedor.Text = vinculo.SupplierCode ?? string.Empty;
            nudCusto.Value = vinculo.CostPrice ?? 0;
            nudPrazo.Value = vinculo.DeliveryDays ?? 0;
            btnRemover.Enabled = true;
        }

        private void btnNovo_Click(object? sender, EventArgs e) => IniciarNovo();

        private void btnFechar_Click(object? sender, EventArgs e) => Close();

        private void btnSalvar_Click(object? sender, EventArgs e)
        {
            if (cboProduto.SelectedIndex < 0)
            {
                Mensagens.Aviso("Selecione um valor no campo \"Produto\".");
                cboProduto.Focus();
                return;
            }

            var vinculo = new SupplierProduct
            {
                SupplierId = _fornecedor.SupplierId,
                ProductId = (int)cboProduto.SelectedValue!,
                SupplierCode = string.IsNullOrWhiteSpace(txtCodigoFornecedor.Text) ? null : txtCodigoFornecedor.Text.Trim(),
                // 0 = não informado (as colunas aceitam NULL)
                CostPrice = nudCusto.Value > 0 ? nudCusto.Value : null,
                DeliveryDays = nudPrazo.Value > 0 ? (int)nudPrazo.Value : null
            };

            try
            {
                bool eraInclusao = _selecionado == null;
                if (eraInclusao)
                    _dao.InsertSupplierProduct(vinculo);
                else
                    _dao.UpdateSupplierProduct(vinculo);

                Mensagens.Sucesso(eraInclusao ? "Produto vinculado ao fornecedor." : "Vínculo alterado com sucesso.");
                AtualizarGrade();
                IniciarNovo();
            }
            catch (MySqlException ex) when (ex.Number == 1062) // a chave (fornecedor, produto) já existe
            {
                Mensagens.Aviso("Este produto já está na lista deste fornecedor.\nSelecione-o na lista para alterar.");
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao salvar no banco de dados:\n" + ex.Message);
            }
        }

        private void btnRemover_Click(object? sender, EventArgs e)
        {
            if (_selecionado == null)
                return;

            if (!Mensagens.Confirmar($"Deseja remover \"{_selecionado.ProductName}\" da lista deste fornecedor?"))
                return;

            try
            {
                _dao.DeleteSupplierProduct(_selecionado.SupplierId, _selecionado.ProductId);
                Mensagens.Sucesso("Produto removido da lista do fornecedor.");
                AtualizarGrade();
                IniciarNovo();
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao remover:\n" + ex.Message);
            }
        }
    }
}
