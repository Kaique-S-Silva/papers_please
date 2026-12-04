using System.Data;
using System.Text;
using MySql.Data.MySqlClient;
using papers_please.src.DAO;
using papers_please.src.Util;

namespace papers_please.src.Forms.Relatorios
{
    /// <summary>
    /// Central de relatórios: escolhe o relatório e o período, gera na grade e exporta para CSV.
    /// Cada relatório é uma entrada da lista <see cref="_relatorios"/>; para criar um novo,
    /// basta escrever a consulta no ReportDAO e acrescentar uma entrada aqui.
    /// </summary>
    public partial class FrmRelatorios : FrmBase
    {
        /// <summary>
        /// Definição de um relatório.
        /// </summary>
        /// <param name="Nome">Texto do combo (e nome sugerido do arquivo CSV).</param>
        /// <param name="UsaPeriodo">Se false, as datas ficam desabilitadas.</param>
        /// <param name="Gerar">Consulta no banco (recebe início e fim do período).</param>
        /// <param name="Colunas">Colunas a exibir, na ordem.</param>
        /// <param name="Resumo">Texto do rodapé (totais) calculado a partir do resultado.</param>
        /// <param name="Traducoes">Colunas com valores do banco a traduzir (coluna → textos).</param>
        private sealed record Relatorio(
            string Nome,
            bool UsaPeriodo,
            Func<DateTime, DateTime, DataTable> Gerar,
            ColunaGrade[] Colunas,
            Func<DataTable, string> Resumo,
            Dictionary<string, IReadOnlyDictionary<string, string>>? Traducoes = null);

        private readonly ReportDAO _dao = new();
        private readonly List<Relatorio> _relatorios;

        /// <summary>Traduções do relatório que está na grade (usadas no CellFormatting).</summary>
        private Dictionary<string, IReadOnlyDictionary<string, string>> _traducoesAtuais = new();

        /// <summary>Relatório que gerou o conteúdo atual da grade (para o nome do CSV).</summary>
        private Relatorio? _gerado;

        public FrmRelatorios()
        {
            InitializeComponent();
            _relatorios = CriarRelatorios();
        }

        private List<Relatorio> CriarRelatorios() =>
        [
            new("Histórico de vendas", true,
                _dao.GetSalesHistory,
                [
                    new("Venda", "Nº", 8),
                    new("Data", "Data", 16, "dd/MM/yyyy HH:mm"),
                    new("Cliente", "Cliente", 25),
                    new("Vendedor", "Vendedor", 20),
                    new("Subtotal", "Subtotal", 12, "C2"),
                    new("Desconto", "Desconto", 12, "C2"),
                    new("Total", "Total", 12, "C2"),
                    new("Pagamento", "Pagamento", 12),
                    new("Status", "Status", 12)
                ],
                t =>
                {
                    var concluidas = t.AsEnumerable().Where(r => r.Field<string>("Status") == "COMPLETED").ToList();
                    return $"{concluidas.Count} venda(s) concluída(s)   |   Faturamento: {concluidas.Sum(r => r.Field<decimal>("Total")):C2}" +
                           $"   |   Canceladas: {t.Rows.Count - concluidas.Count}";
                },
                new() { ["Pagamento"] = Rotulos.FormaPagamento, ["Status"] = Rotulos.StatusVenda }),

            new("Vendas por dia", true,
                _dao.GetSalesByDay,
                [
                    new("Dia", "Dia", 30, "dd/MM/yyyy (ddd)"),
                    new("Vendas", "Vendas", 20),
                    new("Total", "Total", 30, "C2")
                ],
                t =>
                {
                    decimal total = t.AsEnumerable().Sum(r => r.Field<decimal>("Total"));
                    long vendas = t.AsEnumerable().Sum(r => Convert.ToInt64(r["Vendas"]));
                    string media = t.Rows.Count > 0 ? (total / t.Rows.Count).ToString("C2") : "-";
                    return $"{vendas} venda(s) em {t.Rows.Count} dia(s)   |   Total: {total:C2}   |   Média por dia com venda: {media}";
                }),

            new("Produtos mais vendidos (top 20)", true,
                (inicio, fim) => _dao.GetTopProducts(inicio, fim, 20),
                [
                    new("Produto", "Produto", 50),
                    new("Qtd vendida", "Qtd vendida", 20),
                    new("Faturamento", "Faturamento", 25, "C2")
                ],
                t => $"Faturamento dos produtos listados: {t.AsEnumerable().Sum(r => r.Field<decimal>("Faturamento")):C2}"),

            new("Vendas por forma de pagamento", true,
                _dao.GetSalesByPaymentMethod,
                [
                    new("Pagamento", "Forma de pagamento", 40),
                    new("Vendas", "Vendas", 20),
                    new("Total", "Total", 30, "C2")
                ],
                t => $"Total: {t.AsEnumerable().Sum(r => r.Field<decimal>("Total")):C2}",
                new() { ["Pagamento"] = Rotulos.FormaPagamento }),

            new("Posição do estoque", false,
                (_, _) => _dao.GetStockPosition(),
                [
                    new("Código", "Código", 10),
                    new("Produto", "Produto", 40),
                    new("Categoria", "Categoria", 22),
                    new("Qtd", "Qtd", 10),
                    new("Mínimo", "Mínimo", 10),
                    new("Local", "Local", 15),
                    new("Situação", "Situação", 12)
                ],
                t => $"{t.Rows.Count} produto(s) ativo(s)   |   " +
                     $"Com estoque baixo: {t.AsEnumerable().Count(r => r.Field<string>("Situação") == "BAIXO")}",
                new() { ["Situação"] = Rotulos.SituacaoEstoque }),

            new("Produtos com estoque baixo", false,
                (_, _) => _dao.GetLowStockReport(),
                [
                    new("Código", "Código", 10),
                    new("Produto", "Produto", 50),
                    new("Qtd", "Qtd", 12),
                    new("Mínimo", "Mínimo", 12),
                    new("Faltam p/ mínimo", "Faltam p/ mínimo", 16)
                ],
                t => $"{t.Rows.Count} produto(s) precisam de reposição"),

            new("Movimentações de estoque", true,
                _dao.GetMovementsReport,
                [
                    new("Data", "Data", 15, "dd/MM/yyyy HH:mm"),
                    new("Produto", "Produto", 28),
                    new("Tipo", "Tipo", 9),
                    new("Motivo", "Motivo", 10),
                    new("Qtd", "Qtd", 7),
                    new("Usuário", "Usuário", 16),
                    new("Venda", "Venda", 7),
                    new("Pedido", "Pedido", 7),
                    new("Observação", "Observação", 22)
                ],
                t =>
                {
                    long entradas = t.AsEnumerable().Where(r => r.Field<string>("Tipo") == "ENTRY").Sum(r => Convert.ToInt64(r["Qtd"]));
                    long saidas = t.AsEnumerable().Where(r => r.Field<string>("Tipo") == "EXIT").Sum(r => Convert.ToInt64(r["Qtd"]));
                    return $"{t.Rows.Count} movimentação(ões)   |   Unidades que entraram: {entradas}   |   Unidades que saíram: {saidas}";
                },
                new() { ["Tipo"] = Rotulos.TipoMovimento, ["Motivo"] = Rotulos.MotivoMovimento }),

            new("Pedidos de compra", true,
                (inicio, fim) => _dao.GetPurchaseOrders(inicio, fim),
                [
                    new("Pedido", "Nº", 8),
                    new("Data", "Data", 15, "dd/MM/yyyy HH:mm"),
                    new("Fornecedor", "Fornecedor", 28),
                    new("Solicitante", "Solicitante", 18),
                    new("Total", "Total", 13, "C2"),
                    new("Status", "Status", 12),
                    new("Recebido em", "Recebido em", 15, "dd/MM/yyyy HH:mm")
                ],
                t =>
                {
                    var recebidos = t.AsEnumerable().Where(r => r.Field<string>("Status") == "RECEIVED").ToList();
                    int abertos = t.AsEnumerable().Count(r => r.Field<string>("Status") == "OPEN");
                    return $"{t.Rows.Count} pedido(s)   |   Recebidos: {recebidos.Count} ({recebidos.Sum(r => r.Field<decimal>("Total")):C2})" +
                           $"   |   Em aberto: {abertos}";
                },
                new() { ["Status"] = Rotulos.StatusPedido })
        ];

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (EmModoDesign)
                return;

            dtpInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFim.Value = DateTime.Today;

            cboRelatorio.DisplayMember = nameof(Relatorio.Nome);
            cboRelatorio.DataSource = _relatorios;
            btnExportar.Enabled = false;
        }

        private Relatorio? RelatorioSelecionado => cboRelatorio.SelectedItem as Relatorio;

        private void cboRelatorio_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool usaPeriodo = RelatorioSelecionado?.UsaPeriodo ?? true;
            dtpInicio.Enabled = usaPeriodo;
            dtpFim.Enabled = usaPeriodo;
        }

        private void btnGerar_Click(object? sender, EventArgs e)
        {
            var relatorio = RelatorioSelecionado;
            if (relatorio == null)
                return;

            if (relatorio.UsaPeriodo && dtpInicio.Value.Date > dtpFim.Value.Date)
            {
                Invalido(dtpInicio, "A data inicial não pode ser depois da data final.");
                return;
            }

            DataTable dados;
            try
            {
                Cursor = Cursors.WaitCursor;
                dados = relatorio.Gerar(dtpInicio.Value, dtpFim.Value);
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao gerar o relatório:\n" + ex.Message);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            _traducoesAtuais = relatorio.Traducoes ?? new();
            _gerado = relatorio;
            dgvRelatorio.DataSource = dados;
            Grade.MostrarColunas(dgvRelatorio, relatorio.Colunas);

            string periodo = relatorio.UsaPeriodo
                ? $"{dtpInicio.Value:dd/MM/yyyy} a {dtpFim.Value:dd/MM/yyyy}"
                : $"posição em {DateTime.Now:dd/MM/yyyy HH:mm}";
            lblResumo.Text = dados.Rows.Count == 0
                ? $"{relatorio.Nome} ({periodo}): nenhum registro encontrado."
                : $"{relatorio.Nome} ({periodo})   |   {relatorio.Resumo(dados)}";
            btnExportar.Enabled = dados.Rows.Count > 0;
        }

        /// <summary>Mostra em português os valores que o banco guarda em inglês.</summary>
        private void dgvRelatorio_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null)
                return;

            string coluna = dgvRelatorio.Columns[e.ColumnIndex].DataPropertyName;
            if (_traducoesAtuais.TryGetValue(coluna, out var textos) &&
                textos.TryGetValue(e.Value.ToString()!, out var texto))
            {
                e.Value = texto;
                e.FormattingApplied = true;
            }
        }

        /// <summary>
        /// Exporta o que está na grade (colunas visíveis, valores já formatados) para CSV.
        /// Usa ";" e UTF-8 com BOM para abrir direto no Excel em português.
        /// </summary>
        private void btnExportar_Click(object? sender, EventArgs e)
        {
            if (_gerado == null || dgvRelatorio.Rows.Count == 0)
                return;

            using var dialogo = new SaveFileDialog
            {
                Filter = "Arquivo CSV (*.csv)|*.csv",
                FileName = $"{_gerado.Nome} {DateTime.Now:yyyy-MM-dd}.csv".Replace("/", "-"),
                OverwritePrompt = true
            };
            if (dialogo.ShowDialog(this) != DialogResult.OK)
                return;

            var colunas = dgvRelatorio.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            var csv = new StringBuilder();
            csv.AppendLine(string.Join(";", colunas.Select(c => Campo(c.HeaderText))));
            foreach (DataGridViewRow linha in dgvRelatorio.Rows)
            {
                csv.AppendLine(string.Join(";", colunas.Select(c => Campo(linha.Cells[c.Index].FormattedValue?.ToString()))));
            }

            try
            {
                File.WriteAllText(dialogo.FileName, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                Mensagens.Sucesso($"Relatório exportado para:\n{dialogo.FileName}");
            }
            catch (IOException ex)
            {
                Mensagens.Erro("Não foi possível salvar o arquivo (ele está aberto no Excel?):\n" + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Mensagens.Erro("Sem permissão para salvar nesse local:\n" + ex.Message);
            }
        }

        /// <summary>Coloca o valor entre aspas quando ele tem ";", aspas ou quebra de linha.</summary>
        private static string Campo(string? valor)
        {
            valor ??= string.Empty;
            return valor.IndexOfAny([';', '"', '\n', '\r']) >= 0
                ? "\"" + valor.Replace("\"", "\"\"") + "\""
                : valor;
        }
    }
}
