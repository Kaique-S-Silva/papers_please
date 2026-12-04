using System.ComponentModel;
using MySql.Data.MySqlClient;
using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Compras
{
    /// <summary>
    /// Novo pedido de compra: escolhe o fornecedor, monta os itens e grava o pedido como "Em aberto".
    /// O estoque só aumenta quando o pedido for recebido (tela Consultar pedidos).
    /// </summary>
    public partial class FrmPedidoCompra : FrmBase
    {
        /// <summary>Produto que pode entrar no pedido, com o custo sugerido.</summary>
        private sealed record ProdutoCompra(int ProductId, string Nome, decimal Custo, string Unidade);

        /// <summary>Linha da grade de itens. Fica só na memória até o pedido ser gravado.</summary>
        private sealed class ItemPedido
        {
            public int ProductId { get; init; }
            public string Produto { get; init; } = string.Empty;
            public int Quantidade { get; set; }
            public decimal CustoUnitario { get; set; }
            public decimal Subtotal => Quantidade * CustoUnitario;
        }

        private readonly PurchaseOrderDAO _pedidoDao = new();
        private readonly InventoryDAO _inventoryDao = new();
        private readonly BindingList<ItemPedido> _itens = new();

        /// <summary>Produtos ativos, carregados uma vez (a lista do combo é montada a partir dela).</summary>
        private List<Product> _produtos = new();

        public FrmPedidoCompra()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (EmModoDesign)
                return;

            dgvItens.DataSource = _itens;
            Grade.MostrarColunas(dgvItens,
                new ColunaGrade(nameof(ItemPedido.Produto), "Produto", 55),
                new ColunaGrade(nameof(ItemPedido.Quantidade), "Qtd", 12),
                new ColunaGrade(nameof(ItemPedido.CustoUnitario), "Custo unit.", 18, "C2"),
                new ColunaGrade(nameof(ItemPedido.Subtotal), "Subtotal", 18, "C2"));

            try
            {
                _produtos = new ProductDAO().GetAllProducts(onlyActive: true);

                cboFornecedor.DisplayMember = nameof(Opcao<int>.Texto);
                cboFornecedor.ValueMember = nameof(Opcao<int>.Valor);
                cboFornecedor.DataSource = new SupplierDAO().GetAllSuppliers(onlyActive: true)
                    .Select(s => new Opcao<int>(s.SupplierId, s.TradeName ?? s.LegalName))
                    .ToList();
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao carregar fornecedores e produtos:\n" + ex.Message);
            }

            NovoPedido();
        }

        private void NovoPedido()
        {
            _itens.Clear();
            LimparSelecao(cboFornecedor);
            chkTodosProdutos.Checked = false;
            txtObservacao.Clear();
            CarregarProdutos();
            AtualizarTotais();
            cboFornecedor.Focus();
        }

        private int? FornecedorSelecionado => cboFornecedor.SelectedValue as int?;

        private void cboFornecedor_SelectedIndexChanged(object? sender, EventArgs e) => CarregarProdutos();

        private void chkTodosProdutos_CheckedChanged(object? sender, EventArgs e) => CarregarProdutos();

        /// <summary>
        /// Monta o combo de produtos: só os que o fornecedor vende (cadastro "Produtos do fornecedor")
        /// ou todos, se a caixa estiver marcada. O custo sugerido é o do fornecedor; se ele não
        /// tiver informado, usa o preço de custo do produto.
        /// </summary>
        private void CarregarProdutos()
        {
            var lista = new List<ProdutoCompra>();
            int? fornecedor = FornecedorSelecionado;

            if (fornecedor != null)
            {
                try
                {
                    var vinculos = new SupplierProductDAO().GetBySupplier(fornecedor.Value)
                        .ToDictionary(v => v.ProductId);

                    lista = _produtos
                        .Where(p => chkTodosProdutos.Checked || vinculos.ContainsKey(p.ProductId))
                        .Select(p => new ProdutoCompra(
                            p.ProductId,
                            p.Name,
                            vinculos.TryGetValue(p.ProductId, out var v) && v.CostPrice != null ? v.CostPrice.Value : p.CostPrice,
                            p.Unit))
                        .ToList();
                }
                catch (MySqlException ex)
                {
                    Mensagens.Erro("Erro ao carregar os produtos do fornecedor:\n" + ex.Message);
                }
            }

            cboProduto.DisplayMember = nameof(ProdutoCompra.Nome);
            cboProduto.ValueMember = nameof(ProdutoCompra.ProductId);
            cboProduto.DataSource = lista;
            grpItem.Enabled = fornecedor != null;

            if (fornecedor != null && lista.Count == 0 && !chkTodosProdutos.Checked)
                lblEstoqueValor.Text = "Nenhum produto cadastrado para este fornecedor (marque \"Mostrar todos\").";

            LimparItem();
        }

        private void LimparItem()
        {
            LimparSelecao(cboProduto);
            nudQuantidade.Value = 1;
            nudCusto.Value = 0;
            if (cboProduto.Items.Count > 0 || !grpItem.Enabled)
                lblEstoqueValor.Text = "-";
        }

        private ProdutoCompra? ProdutoSelecionado => cboProduto.SelectedItem as ProdutoCompra;

        private void cboProduto_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var produto = ProdutoSelecionado;
            if (produto == null)
                return;

            nudCusto.Value = Math.Min(produto.Custo, nudCusto.Maximum);
            try
            {
                var estoque = _inventoryDao.GetInventoryByProductId(produto.ProductId);
                lblEstoqueValor.Text = estoque == null
                    ? "-"
                    : $"{estoque.Quantity} {produto.Unidade} (mínimo {estoque.MinStock})";
                lblEstoqueValor.ForeColor = estoque != null && estoque.Quantity <= estoque.MinStock
                    ? Tema.CorAlerta
                    : Tema.CorTexto;
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao consultar o estoque:\n" + ex.Message);
            }
        }

        private void btnAdicionar_Click(object? sender, EventArgs e)
        {
            if (FornecedorSelecionado == null)
            {
                Invalido(cboFornecedor, "Selecione o fornecedor.");
                return;
            }

            var produto = ProdutoSelecionado;
            if (produto == null)
            {
                Invalido(cboProduto, "Selecione o produto.");
                return;
            }

            if (nudCusto.Value <= 0 &&
                !Mensagens.Confirmar($"O custo de \"{produto.Nome}\" está zerado. Adicionar mesmo assim?"))
            {
                nudCusto.Focus();
                return;
            }

            int quantidade = (int)nudQuantidade.Value;

            // O banco não aceita o mesmo produto duas vezes no pedido: soma na linha existente
            // e fica valendo o último custo informado.
            var existente = _itens.FirstOrDefault(i => i.ProductId == produto.ProductId);
            if (existente != null)
            {
                existente.Quantidade += quantidade;
                existente.CustoUnitario = nudCusto.Value;
                _itens.ResetBindings();
            }
            else
            {
                _itens.Add(new ItemPedido
                {
                    ProductId = produto.ProductId,
                    Produto = produto.Nome,
                    Quantidade = quantidade,
                    CustoUnitario = nudCusto.Value
                });
            }

            AtualizarTotais();
            LimparItem();
            cboProduto.Focus();
        }

        private void btnRemoverItem_Click(object? sender, EventArgs e)
        {
            if (dgvItens.CurrentRow?.DataBoundItem is not ItemPedido item)
            {
                Mensagens.Aviso("Selecione na lista o item que deseja remover.");
                return;
            }

            _itens.Remove(item);
            AtualizarTotais();
        }

        private void AtualizarTotais()
        {
            cardTotal.Valor = _itens.Sum(i => i.Subtotal).ToString("C2");
            btnGravar.Enabled = _itens.Count > 0;

            // Os itens pertencem ao fornecedor escolhido: para trocar, é preciso esvaziar a lista.
            cboFornecedor.Enabled = _itens.Count == 0;
        }

        private void btnGravar_Click(object? sender, EventArgs e)
        {
            if (FornecedorSelecionado is not int fornecedor)
            {
                Invalido(cboFornecedor, "Selecione o fornecedor.");
                return;
            }

            if (_itens.Count == 0)
            {
                Invalido(cboProduto, "Adicione pelo menos um item ao pedido.");
                return;
            }

            decimal total = _itens.Sum(i => i.Subtotal);
            if (!Mensagens.Confirmar($"Gravar o pedido para {cboFornecedor.Text} no valor de {total:C2}?"))
                return;

            var pedido = new PurchaseOrder
            {
                SupplierId = fornecedor,
                UserId = Session.CurrentUser!.UserId,
                OrderDate = DateTime.Now,
                Observation = TextoOuNulo(txtObservacao)
            };
            var itens = _itens.Select(i => new PurchaseOrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantidade,
                UnitCost = i.CustoUnitario
            }).ToList();

            try
            {
                int numero = _pedidoDao.CreatePurchaseOrder(pedido, itens);
                Mensagens.Sucesso($"Pedido nº {numero} gravado (em aberto).\n" +
                                  "O estoque será atualizado quando o pedido for recebido em \"Consultar pedidos\".");
                NovoPedido();
            }
            catch (ArgumentException ex)
            {
                Mensagens.Aviso(ex.Message);
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao gravar o pedido (nada foi gravado):\n" + ex.Message);
            }
        }

        private void btnLimpar_Click(object? sender, EventArgs e)
        {
            if (_itens.Count > 0 && !Mensagens.Confirmar("Descartar o pedido em andamento?"))
                return;

            NovoPedido();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_itens.Count > 0 && !Mensagens.Confirmar("Há um pedido em andamento. Deseja sair e descartá-lo?"))
                e.Cancel = true;

            base.OnFormClosing(e);
        }
    }
}
