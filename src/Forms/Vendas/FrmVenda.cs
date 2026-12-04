using System.ComponentModel;
using MySql.Data.MySqlClient;
using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Vendas
{
    /// <summary>
    /// Tela de venda (frente de caixa): monta a lista de itens e grava tudo de uma vez.
    /// A gravação (venda + itens + baixa de estoque + movimentações) é uma única transação no
    /// <see cref="SaleDAO.CreateSale"/>: ou grava tudo, ou nada.
    /// </summary>
    public partial class FrmVenda : FrmBase
    {
        /// <summary>
        /// Linha da grade de itens. Fica só na memória até a venda ser finalizada.
        /// </summary>
        private sealed class ItemVenda
        {
            public int ProductId { get; init; }
            public string Produto { get; init; } = string.Empty;
            public int Quantidade { get; set; }
            public decimal PrecoUnitario { get; init; }
            /// <summary>Percentual da promoção vigente no momento em que o item entrou na venda.</summary>
            public decimal PercentualPromocao { get; init; }

            public decimal Desconto => Math.Round(Quantidade * PrecoUnitario * PercentualPromocao / 100m, 2);
            public decimal Subtotal => Quantidade * PrecoUnitario - Desconto;
        }

        private readonly SaleDAO _saleDao = new();
        private readonly InventoryDAO _inventoryDao = new();
        private readonly SpecialOfferDAO _offerDao = new();
        private readonly BindingList<ItemVenda> _itens = new();

        /// <summary>Preço, promoção e estoque do produto escolhido no combo (consultados ao escolher).</summary>
        private decimal _percentualAtual;
        private int _estoqueAtual;

        public FrmVenda()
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
                new ColunaGrade(nameof(ItemVenda.Produto), "Produto", 55),
                new ColunaGrade(nameof(ItemVenda.Quantidade), "Qtd", 12),
                new ColunaGrade(nameof(ItemVenda.PrecoUnitario), "Preço unit.", 18, "C2"),
                new ColunaGrade(nameof(ItemVenda.Desconto), "Desc. promoção", 18, "C2"),
                new ColunaGrade(nameof(ItemVenda.Subtotal), "Subtotal", 18, "C2"));

            cboPagamento.DisplayMember = nameof(Opcao<PaymentMethod>.Texto);
            cboPagamento.ValueMember = nameof(Opcao<PaymentMethod>.Valor);
            cboPagamento.DataSource = Rotulos.Opcoes<PaymentMethod>(Rotulos.FormaPagamento);

            CarregarListas();
            NovaVenda();
        }

        /// <summary>Clientes e produtos ativos para os combos.</summary>
        private void CarregarListas()
        {
            try
            {
                // Primeira opção = venda sem cliente identificado (customer_id fica NULL).
                var clientes = new List<Opcao<int?>> { new(null, "Consumidor final") };
                clientes.AddRange(new CustomerDAO().GetAllCustomers(onlyActive: true)
                    .Select(c => new Opcao<int?>(c.CustomerId, c.CPF == null ? c.FullName : $"{c.FullName} (CPF {c.CPF})")));
                cboCliente.DisplayMember = nameof(Opcao<int?>.Texto);
                cboCliente.ValueMember = nameof(Opcao<int?>.Valor);
                cboCliente.DataSource = clientes;

                cboProduto.DisplayMember = nameof(Product.Name);
                cboProduto.ValueMember = nameof(Product.ProductId);
                cboProduto.DataSource = new ProductDAO().GetAllProducts(onlyActive: true);
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao carregar clientes e produtos:\n" + ex.Message);
            }
        }

        private void NovaVenda()
        {
            _itens.Clear();
            cboCliente.SelectedIndex = cboCliente.Items.Count > 0 ? 0 : -1;   // consumidor final
            LimparSelecao(cboPagamento);
            nudDesconto.Value = 0;
            LimparItem();
            AtualizarTotais();
        }

        private void LimparItem()
        {
            LimparSelecao(cboProduto);
            nudQuantidade.Value = 1;
            lblPrecoValor.Text = "-";
            lblDisponivelValor.Text = "-";
            cboProduto.Focus();
        }

        private Product? ProdutoSelecionado => cboProduto.SelectedItem as Product;

        private void cboProduto_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var produto = ProdutoSelecionado;
            if (produto == null)
            {
                lblPrecoValor.Text = "-";
                lblDisponivelValor.Text = "-";
                return;
            }

            try
            {
                _percentualAtual = _offerDao.GetCurrentDiscountPercent(produto.ProductId);
                _estoqueAtual = _inventoryDao.GetInventoryByProductId(produto.ProductId)?.Quantity ?? 0;
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao consultar o produto:\n" + ex.Message);
                return;
            }

            lblPrecoValor.Text = _percentualAtual > 0
                ? $"{produto.SalePrice:C2}  (promoção: -{_percentualAtual:0.##}%)"
                : produto.SalePrice.ToString("C2");
            lblDisponivelValor.Text = $"{_estoqueAtual} {produto.Unit}";
            lblDisponivelValor.ForeColor = _estoqueAtual > 0 ? Tema.CorTexto : Tema.CorAlerta;
        }

        private void btnAdicionar_Click(object? sender, EventArgs e)
        {
            var produto = ProdutoSelecionado;
            if (produto == null)
            {
                Invalido(cboProduto, "Selecione o produto.");
                return;
            }

            int quantidade = (int)nudQuantidade.Value;

            // O banco não aceita o mesmo produto duas vezes na venda: soma na linha que já existe.
            var existente = _itens.FirstOrDefault(i => i.ProductId == produto.ProductId);
            int totalPedido = quantidade + (existente?.Quantidade ?? 0);

            if (totalPedido > _estoqueAtual)
            {
                Invalido(nudQuantidade, $"Estoque insuficiente de \"{produto.Name}\".\n" +
                                        $"Disponível: {_estoqueAtual}. Na venda: {totalPedido}.");
                return;
            }

            if (existente != null)
            {
                existente.Quantidade = totalPedido;
                _itens.ResetBindings();
            }
            else
            {
                _itens.Add(new ItemVenda
                {
                    ProductId = produto.ProductId,
                    Produto = produto.Name,
                    Quantidade = quantidade,
                    PrecoUnitario = produto.SalePrice,
                    PercentualPromocao = _percentualAtual
                });
            }

            AtualizarTotais();
            LimparItem();
        }

        private void btnRemoverItem_Click(object? sender, EventArgs e)
        {
            if (dgvItens.CurrentRow?.DataBoundItem is not ItemVenda item)
            {
                Mensagens.Aviso("Selecione na lista o item que deseja remover.");
                return;
            }

            _itens.Remove(item);
            AtualizarTotais();
        }

        private decimal Subtotal => _itens.Sum(i => i.Subtotal);

        private void nudDesconto_ValueChanged(object? sender, EventArgs e) => AtualizarTotais();

        private void AtualizarTotais()
        {
            decimal subtotal = Subtotal;

            // O desconto da venda não pode passar do subtotal (o total ficaria negativo).
            nudDesconto.Maximum = subtotal;
            decimal total = subtotal - nudDesconto.Value;

            cardSubtotal.Valor = subtotal.ToString("C2");
            cardTotal.Valor = total.ToString("C2");
            btnFinalizar.Enabled = _itens.Count > 0;
        }

        private void btnFinalizar_Click(object? sender, EventArgs e)
        {
            if (_itens.Count == 0)
            {
                Invalido(cboProduto, "Adicione pelo menos um item à venda.");
                return;
            }

            if (!ValidarSelecao(cboPagamento, "Pagamento"))
                return;

            var venda = new Sale
            {
                CustomerId = (int?)cboCliente.SelectedValue,
                UserId = Session.CurrentUser!.UserId,
                SaleDate = DateTime.Now,
                Discount = nudDesconto.Value,
                PaymentMethod = (PaymentMethod)cboPagamento.SelectedValue!
            };
            var itens = _itens.Select(i => new SaleItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantidade,
                UnitPrice = i.PrecoUnitario,
                Discount = i.Desconto
            }).ToList();

            decimal total = Subtotal - nudDesconto.Value;
            if (!Mensagens.Confirmar($"Finalizar a venda de {total:C2} ({cboPagamento.Text})?"))
                return;

            try
            {
                int numero = _saleDao.CreateSale(venda, itens);
                Mensagens.Sucesso($"Venda nº {numero} registrada.\nTotal: {venda.TotalValue:C2}");
                CarregarListas();   // o estoque mudou
                NovaVenda();
            }
            catch (InvalidOperationException ex)   // estoque insuficiente (alguém vendeu antes)
            {
                Mensagens.Aviso(ex.Message + "\n\nNada foi gravado. Ajuste a quantidade e tente de novo.");
            }
            catch (ArgumentException ex)           // dados inválidos (validação do DAO)
            {
                Mensagens.Aviso(ex.Message);
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao gravar a venda (nada foi gravado):\n" + ex.Message);
            }
        }

        private void btnLimpar_Click(object? sender, EventArgs e)
        {
            if (_itens.Count > 0 && !Mensagens.Confirmar("Descartar a venda em andamento?"))
                return;

            NovaVenda();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_itens.Count > 0 && !Mensagens.Confirmar("Há uma venda em andamento. Deseja sair e descartá-la?"))
                e.Cancel = true;

            base.OnFormClosing(e);
        }
    }
}
