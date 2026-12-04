using System.Data;
using MySql.Data.MySqlClient;
using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Estoque
{
    /// <summary>
    /// Posição do estoque, extrato de movimentações por produto e lançamento de
    /// movimentações manuais (ajuste, perda, devolução). Vendas e compras não são
    /// lançadas aqui: elas movimentam o estoque sozinhas.
    /// </summary>
    public partial class FrmEstoque : FrmBase
    {
        /// <summary>Motivos permitidos em cada tipo de movimentação manual.</summary>
        private static readonly Dictionary<InventoryMovementType, ReasonForMovement[]> MotivosPorTipo = new()
        {
            [InventoryMovementType.ENTRY] = [ReasonForMovement.ADJUSTMENT, ReasonForMovement.RETURN],
            [InventoryMovementType.EXIT] = [ReasonForMovement.ADJUSTMENT, ReasonForMovement.LOSS]
        };

        private readonly ReportDAO _reportDao = new();
        private readonly InventoryDAO _inventoryDao = new();

        /// <summary>Posição do estoque; a grade mostra uma DataView filtrada dela.</summary>
        private DataTable _posicao = new();

        /// <summary>Evita reações em cascata enquanto a grade é recarregada.</summary>
        private bool _carregando;

        public FrmEstoque()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (EmModoDesign)
                return;

            cboTipo.DisplayMember = nameof(Opcao<InventoryMovementType>.Texto);
            cboTipo.ValueMember = nameof(Opcao<InventoryMovementType>.Valor);
            cboTipo.DataSource = Rotulos.Opcoes<InventoryMovementType>(Rotulos.TipoMovimento);

            Grade.Traduzir(dgvEstoque, "Situação", Rotulos.SituacaoEstoque);
            Grade.Traduzir(dgvHistorico, "Tipo", Rotulos.TipoMovimento);
            Grade.Traduzir(dgvHistorico, "Motivo", Rotulos.MotivoMovimento);
            dgvEstoque.CellFormatting += dgvEstoque_CellFormatting;

            CarregarProdutos();
            CarregarPosicao();
            LimparMovimento();
        }

        #region Posição do estoque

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

        private void CarregarPosicao()
        {
            try
            {
                _posicao = _reportDao.GetStockPosition();
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao consultar o estoque:\n" + ex.Message);
                return;
            }

            cardProdutos.Valor = _posicao.Rows.Count.ToString();
            int baixo = _posicao.AsEnumerable().Count(r => r.Field<string>("Situação") == "BAIXO");
            cardBaixo.Valor = baixo.ToString();
            cardBaixo.EmAlerta = baixo > 0;

            AplicarFiltro();
        }

        private void btnAtualizar_Click(object? sender, EventArgs e) => CarregarPosicao();

        private void txtBusca_TextChanged(object? sender, EventArgs e) => AplicarFiltro();

        /// <summary>Filtra a grade na memória (sem voltar ao banco).</summary>
        private void AplicarFiltro()
        {
            var filtros = new List<string>();

            string texto = txtBusca.Text.Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
            if (texto.Length > 0)
                filtros.Add($"(Produto LIKE '%{texto}%' OR Categoria LIKE '%{texto}%' OR Local LIKE '%{texto}%')");
            if (chkSomenteBaixo.Checked)
                filtros.Add("[Situação] = 'BAIXO'");

            _carregando = true;
            dgvEstoque.DataSource = new DataView(_posicao) { RowFilter = string.Join(" AND ", filtros) };
            Grade.MostrarColunas(dgvEstoque,
                new ColunaGrade("Código", "Código", 10),
                new ColunaGrade("Produto", "Produto", 40),
                new ColunaGrade("Categoria", "Categoria", 22),
                new ColunaGrade("Qtd", "Qtd", 10),
                new ColunaGrade("Mínimo", "Mínimo", 10),
                new ColunaGrade("Local", "Local", 15),
                new ColunaGrade("Situação", "Situação", 12));
            dgvEstoque.ClearSelection();
            dgvEstoque.CurrentCell = null;
            _carregando = false;
        }

        /// <summary>Destaca em vermelho os produtos com estoque baixo.</summary>
        private void dgvEstoque_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvEstoque.Rows[e.RowIndex].DataBoundItem is not DataRowView linha)
                return;

            if (linha["Situação"] as string == "BAIXO")
                e.CellStyle!.ForeColor = Tema.CorAlerta;
        }

        /// <summary>Clicar num produto da grade já o escolhe para a movimentação.</summary>
        private void dgvEstoque_SelectionChanged(object? sender, EventArgs e)
        {
            if (_carregando || dgvEstoque.SelectedRows.Count == 0)
                return;

            if (dgvEstoque.SelectedRows[0].DataBoundItem is DataRowView linha)
                cboProduto.SelectedValue = Convert.ToInt32(linha["Código"]);
        }

        #endregion

        #region Movimentação manual

        private Product? ProdutoSelecionado => cboProduto.SelectedItem as Product;

        private void cboProduto_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var produto = ProdutoSelecionado;
            if (produto == null)
            {
                lblEstoqueValor.Text = "-";
                dgvHistorico.DataSource = null;
                grpHistorico.Text = "Movimentações do produto selecionado";
                return;
            }

            try
            {
                var estoque = _inventoryDao.GetInventoryByProductId(produto.ProductId);
                int quantidade = estoque?.Quantity ?? 0;
                lblEstoqueValor.Text = $"{quantidade} {produto.Unit}";
                lblEstoqueValor.ForeColor = estoque != null && quantidade <= estoque.MinStock ? Tema.CorAlerta : Tema.CorTexto;

                dgvHistorico.DataSource = _reportDao.GetProductMovements(produto.ProductId);
                Grade.MostrarColunas(dgvHistorico,
                    new ColunaGrade("Data", "Data", 18, "dd/MM/yyyy HH:mm"),
                    new ColunaGrade("Tipo", "Tipo", 10),
                    new ColunaGrade("Motivo", "Motivo", 12),
                    new ColunaGrade("Qtd", "Qtd", 8),
                    new ColunaGrade("Usuário", "Usuário", 20),
                    new ColunaGrade("Venda", "Venda", 8),
                    new ColunaGrade("Pedido", "Pedido", 8),
                    new ColunaGrade("Observação", "Observação", 30));
                grpHistorico.Text = $"Movimentações de \"{produto.Name}\" (últimas 200)";
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao consultar o produto:\n" + ex.Message);
            }
        }

        private void cboTipo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Sem tipo escolhido, o combo de motivo fica vazio (Opcoes sem valores traria todos).
            var motivos = cboTipo.SelectedValue is InventoryMovementType tipo
                ? Rotulos.Opcoes(Rotulos.MotivoMovimento, MotivosPorTipo[tipo])
                : new List<Opcao<ReasonForMovement>>();

            cboMotivo.DisplayMember = nameof(Opcao<ReasonForMovement>.Texto);
            cboMotivo.ValueMember = nameof(Opcao<ReasonForMovement>.Valor);
            cboMotivo.DataSource = motivos;
            LimparSelecao(cboMotivo);
        }

        private void LimparMovimento()
        {
            LimparSelecao(cboProduto);
            LimparSelecao(cboTipo);
            nudQuantidade.Value = 1;
            txtObservacao.Clear();
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            var produto = ProdutoSelecionado;
            if (produto == null)
            {
                Invalido(cboProduto, "Selecione o produto.");
                return;
            }

            if (!ValidarSelecao(cboTipo, "Tipo") || !ValidarSelecao(cboMotivo, "Motivo"))
                return;

            var tipo = (InventoryMovementType)cboTipo.SelectedValue!;
            var motivo = (ReasonForMovement)cboMotivo.SelectedValue!;
            int quantidade = (int)nudQuantidade.Value;
            string? observacao = TextoOuNulo(txtObservacao);

            // Ajuste e perda sem explicação dificultam a auditoria do estoque.
            if (observacao == null && motivo != ReasonForMovement.RETURN)
            {
                Invalido(txtObservacao, "Informe na observação o motivo do ajuste ou da perda.");
                return;
            }

            if (!Mensagens.Confirmar($"Registrar {cboTipo.Text.ToLower()} de {quantidade} {produto.Unit} " +
                                     $"de \"{produto.Name}\" ({cboMotivo.Text})?"))
                return;

            try
            {
                _inventoryDao.RegisterMovement(new InventoryMovement
                {
                    ProductId = produto.ProductId,
                    UserId = Session.CurrentUser!.UserId,
                    MovementType = tipo,
                    Reason = motivo,
                    Quantity = quantidade,
                    Observation = observacao
                });

                Mensagens.Sucesso("Movimentação registrada.");
                int produtoId = produto.ProductId;
                CarregarPosicao();
                LimparMovimento();
                cboProduto.SelectedValue = produtoId;   // mostra o saldo e o extrato atualizados
            }
            catch (InvalidOperationException)   // saída maior que o saldo
            {
                Invalido(nudQuantidade, $"Estoque insuficiente: há {lblEstoqueValor.Text} de \"{produto.Name}\".");
            }
            catch (ArgumentException ex)
            {
                Mensagens.Aviso(ex.Message);
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao registrar a movimentação (nada foi gravado):\n" + ex.Message);
            }
        }

        #endregion
    }
}
