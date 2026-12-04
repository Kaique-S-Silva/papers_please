namespace papers_please.src.Util
{
    /// <summary>
    /// Uma coluna a exibir na grade: nome da propriedade/coluna de dados, título, largura proporcional
    /// e formato opcional (ex.: "C2" para moeda, "dd/MM/yyyy HH:mm" para data e hora).
    /// </summary>
    public sealed record ColunaGrade(string Nome, string Titulo, float Peso = 100, string? Formato = null);

    /// <summary>
    /// Ajudantes para configurar DataGridView em telas que não são cadastros
    /// (venda, compra, estoque, relatórios). O FrmCadastroBase tem os seus próprios.
    /// </summary>
    public static class Grade
    {
        private static readonly HashSet<Type> TiposNumericos =
            [typeof(int), typeof(long), typeof(decimal), typeof(double), typeof(uint), typeof(ulong)];

        /// <summary>
        /// Mostra só as colunas informadas, na ordem informada; as demais ficam ocultas.
        /// Chame depois de atribuir o DataSource. Números ficam alinhados à direita.
        /// </summary>
        public static void MostrarColunas(DataGridView grade, params ColunaGrade[] colunas)
        {
            foreach (DataGridViewColumn coluna in grade.Columns)
                coluna.Visible = false;

            int posicao = 0;
            foreach (var definicao in colunas)
            {
                var coluna = grade.Columns[definicao.Nome];
                if (coluna == null)
                    continue;

                coluna.Visible = true;
                coluna.DisplayIndex = posicao++;
                coluna.HeaderText = definicao.Titulo;
                coluna.FillWeight = definicao.Peso;

                if (definicao.Formato != null)
                    coluna.DefaultCellStyle.Format = definicao.Formato;

                var tipo = Nullable.GetUnderlyingType(coluna.ValueType ?? typeof(object)) ?? coluna.ValueType;
                if (tipo != null && TiposNumericos.Contains(tipo))
                    coluna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        /// <summary>
        /// Exibe os valores de uma coluna traduzidos (ex.: "CASH" → "Dinheiro").
        /// Só muda o que aparece na tela; o valor de verdade continua o do banco.
        /// Chame uma vez por grade (no OnLoad), não a cada recarga.
        /// </summary>
        public static void Traduzir(DataGridView grade, string coluna, IReadOnlyDictionary<string, string> textos)
        {
            grade.CellFormatting += (_, e) =>
            {
                if (e.ColumnIndex < 0 || e.Value == null)
                    return;
                if (grade.Columns[e.ColumnIndex].DataPropertyName != coluna)
                    return;

                if (textos.TryGetValue(e.Value.ToString()!, out var texto))
                {
                    e.Value = texto;
                    e.FormattingApplied = true;
                }
            };
        }
    }
}
