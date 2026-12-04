using MySql.Data.MySqlClient;
using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Cadastros
{
    /// <summary>
    /// Produtos de uma promoção e o percentual de desconto de cada um (tabela N:N special_offer_products).
    /// Aberta pelo botão "Produtos..." do cadastro de promoções.
    /// </summary>
    /// <remarks>
    /// Mesmo esquema de <see cref="FrmProdutosFornecedor"/>: a chave é o par promoção + produto
    /// e o vínculo é apagado de verdade, porque o desconto já aplicado fica gravado no item da venda.
    /// </remarks>
    public partial class FrmProdutosPromocao : FrmBase
    {
        private readonly SpecialOfferDAO _dao = new();
        private readonly SpecialOffer _promocao;

        /// <summary>Vínculo selecionado na grade; null = incluindo um produto novo.</summary>
        private SpecialOfferProduct? _selecionado;

        /// <summary>Vínculos atuais (para avisar quando o produto já está na promoção).</summary>
        private List<SpecialOfferProduct> _vinculos = new();

        /// <summary>Evita reagir à seleção da grade enquanto ela está sendo recarregada.</summary>
        private bool _carregandoGrade;

        // Construtor sem parâmetros: obrigatório para o designer abrir a tela.
        public FrmProdutosPromocao()
        {
            InitializeComponent();
            _promocao = new SpecialOffer();
        }

        public FrmProdutosPromocao(SpecialOffer promocao) : this()
        {
            _promocao = promocao;
            Text = $"Produtos da promoção: {promocao.Name} ({promocao.StartDate:dd/MM/yyyy} a {promocao.EndDate:dd/MM/yyyy})";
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

        /// <summary>Só produtos ativos entram em promoção.</summary>
        private void CarregarProdutos()
        {
            try
            {
                cboProduto.DisplayMember = nameof(Product.Name);
                cboProduto.ValueMember = nameof(Product.ProductId);
                cboProduto.DataSource = new ProductDAO().GetAllProducts(onlyActive: true);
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
                _vinculos = _dao.GetOfferProducts(_promocao.SpecialOfferId);
                dgvProdutos.DataSource = _vinculos;
                Grade.MostrarColunas(dgvProdutos,
                    new ColunaGrade(nameof(SpecialOfferProduct.ProductName), "Produto", 55),
                    new ColunaGrade(nameof(SpecialOfferProduct.ProductSalePrice), "Preço atual", 18, "C2"),
                    new ColunaGrade(nameof(SpecialOfferProduct.DiscountPercentage), "Desconto (%)", 15, "0.##"),
                    new ColunaGrade(nameof(SpecialOfferProduct.PromotionalPrice), "Preço promocional", 20, "C2"));
                dgvProdutos.ClearSelection();
                dgvProdutos.CurrentCell = null;
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao carregar os produtos da promoção:\n" + ex.Message);
            }
            finally
            {
                _carregandoGrade = false;
            }
        }

        /// <summary>Volta para o modo de inclusão: sem seleção e campos limpos.</summary>
        private void IniciarNovo()
        {
            _selecionado = null;
            dgvProdutos.ClearSelection();
            LimparSelecao(cboProduto);
            cboProduto.Enabled = true;   // na inclusão pode escolher o produto
            nudDesconto.Value = 10;
            btnRemover.Enabled = false;
            AtualizarPrecos();
            cboProduto.Focus();
        }

        private Product? ProdutoSelecionado => cboProduto.SelectedItem as Product;

        private void cboProduto_SelectedIndexChanged(object? sender, EventArgs e) => AtualizarPrecos();

        private void nudDesconto_ValueChanged(object? sender, EventArgs e) => AtualizarPrecos();

        /// <summary>Mostra o preço atual e como ele fica com o desconto informado.</summary>
        private void AtualizarPrecos()
        {
            var produto = ProdutoSelecionado;
            if (produto == null)
            {
                lblPrecoValor.Text = "-";
                lblPromocionalValor.Text = "-";
                return;
            }

            var simulacao = new SpecialOfferProduct
            {
                DiscountPercentage = nudDesconto.Value,
                ProductSalePrice = produto.SalePrice
            };
            lblPrecoValor.Text = produto.SalePrice.ToString("C2");
            lblPromocionalValor.Text = simulacao.PromotionalPrice?.ToString("C2") ?? "-";

            // Vender abaixo do custo costuma ser engano de digitação: destaca em vermelho.
            lblPromocionalValor.ForeColor = simulacao.PromotionalPrice < produto.CostPrice ? Tema.CorAlerta : Tema.CorTexto;
        }

        private void dgvProdutos_SelectionChanged(object? sender, EventArgs e)
        {
            if (_carregandoGrade || dgvProdutos.SelectedRows.Count == 0)
                return;

            if (dgvProdutos.SelectedRows[0].DataBoundItem is not SpecialOfferProduct vinculo)
                return;

            _selecionado = vinculo;
            cboProduto.SelectedValue = vinculo.ProductId;
            cboProduto.Enabled = false;   // o produto faz parte da chave: para trocar, remova e inclua de novo
            nudDesconto.Value = Math.Clamp(vinculo.DiscountPercentage, nudDesconto.Minimum, nudDesconto.Maximum);
            btnRemover.Enabled = true;
        }

        private void btnNovo_Click(object? sender, EventArgs e) => IniciarNovo();

        private void btnFechar_Click(object? sender, EventArgs e) => Close();

        private void btnSalvar_Click(object? sender, EventArgs e)
        {
            var produto = ProdutoSelecionado;
            if (produto == null)
            {
                Invalido(cboProduto, "Selecione um valor no campo \"Produto\".");
                return;
            }

            bool eraInclusao = _selecionado == null;

            // O DAO faz "insere ou atualiza": sem este aviso, incluir de novo trocaria o desconto sem querer.
            if (eraInclusao && _vinculos.Any(v => v.ProductId == produto.ProductId))
            {
                Mensagens.Aviso("Este produto já está nesta promoção.\nSelecione-o na lista para alterar o desconto.");
                return;
            }

            decimal precoPromocional = produto.SalePrice - Math.Round(produto.SalePrice * nudDesconto.Value / 100m, 2);
            if (precoPromocional < produto.CostPrice &&
                !Mensagens.Confirmar($"Com {nudDesconto.Value:0.##}% de desconto, \"{produto.Name}\" sai por {precoPromocional:C2}, " +
                                     $"abaixo do custo ({produto.CostPrice:C2}).\n\nGravar mesmo assim?"))
                return;

            try
            {
                _dao.SaveOfferProduct(new SpecialOfferProduct
                {
                    SpecialOfferId = _promocao.SpecialOfferId,
                    ProductId = produto.ProductId,
                    DiscountPercentage = nudDesconto.Value
                });

                Mensagens.Sucesso(eraInclusao ? "Produto incluído na promoção." : "Desconto alterado com sucesso.");
                AtualizarGrade();
                IniciarNovo();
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

            if (!Mensagens.Confirmar($"Deseja remover \"{_selecionado.ProductName}\" desta promoção?"))
                return;

            try
            {
                _dao.RemoveOfferProduct(_selecionado.SpecialOfferId, _selecionado.ProductId);
                Mensagens.Sucesso("Produto removido da promoção.");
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
