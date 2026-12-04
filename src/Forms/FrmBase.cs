using System.ComponentModel;
using papers_please.src.Util;

namespace papers_please.src.Forms
{
    /// <summary>
    /// Formulário base do sistema. Todos os formulários herdam dele
    /// (": FrmBase" em vez de ": Form") para receber o mesmo visual,
    /// definido em <see cref="Tema"/>, sem repetir configuração em cada tela.
    /// </summary>
    /// <remarks>
    /// Valores definidos no designer do formulário filho têm prioridade sobre os
    /// do construtor daqui, porque o InitializeComponent do filho roda depois.
    /// </remarks>
    public class FrmBase : Form
    {
        // Construtor sem parâmetros: obrigatório para o designer abrir os formulários filhos.
        public FrmBase()
        {
            StartPosition = FormStartPosition.CenterScreen;
            Font = Tema.Fonte;
        }

        /// <summary>
        /// True quando o formulário está aberto no designer do Visual Studio
        /// (e não rodando de verdade). Use para não acessar o banco no designer.
        /// </summary>
        protected bool EmModoDesign =>
            DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        protected override void OnLoad(EventArgs e)
        {
            // No designer, apenas mostra os controles como foram desenhados.
            if (!EmModoDesign)
                AplicarTema(this);

            base.OnLoad(e);
        }

        /// <summary>
        /// Percorre todos os controles da tela, inclusive os que estão dentro
        /// de Panels, GroupBoxes e TableLayoutPanels, aplicando o estilo de cada tipo.
        /// </summary>
        private static void AplicarTema(Control pai)
        {
            foreach (Control controle in pai.Controls)
            {
                switch (controle)
                {
                    case DataGridView grade:
                        EstilizarGrade(grade);
                        break;

                    case Button botao:
                        EstilizarBotao(botao);
                        break;
                }

                if (controle.HasChildren)
                    AplicarTema(controle);
            }
        }

        private static void EstilizarGrade(DataGridView grade)
        {
            grade.BackgroundColor = Tema.CorFundoGrade;
            grade.RowHeadersVisible = false;
            grade.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grade.MultiSelect = false;
            grade.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grade.AllowUserToResizeRows = false;
            grade.AllowUserToDeleteRows = false;

            // Grades de listagem são somente leitura; use Tag = "editavel" para liberar edição.
            bool editavel = TemTag(grade, Tema.TagEditavel);
            grade.ReadOnly = !editavel;
            grade.AllowUserToAddRows = false;
        }

        private static void EstilizarBotao(Button botao)
        {
            botao.Size = Tema.TamanhoBotao;
            botao.Cursor = Cursors.Hand;

            if (TemTag(botao, Tema.TagPrimario))
                PintarBotao(botao, Tema.CorPrimaria);
            else if (TemTag(botao, Tema.TagPerigo))
                PintarBotao(botao, Tema.CorAlerta);
        }

        private static void PintarBotao(Button botao, Color fundo)
        {
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;
            botao.UseVisualStyleBackColor = false;
            botao.BackColor = fundo;
            botao.ForeColor = Tema.CorTextoBotaoColorido;
        }

        private static bool TemTag(Control controle, string tag) =>
            string.Equals(controle.Tag as string, tag, StringComparison.OrdinalIgnoreCase);

        #region Ajudantes de validação e campos (usados por todas as telas)

        /// <summary>
        /// Valida um campo obrigatório. Se estiver vazio, avisa, coloca o foco nele e retorna false.
        /// </summary>
        protected static bool ValidarObrigatorio(TextBox campo, string nomeDoCampo)
        {
            if (!string.IsNullOrWhiteSpace(campo.Text))
                return true;

            Mensagens.Aviso($"O campo \"{nomeDoCampo}\" é obrigatório.");
            campo.Focus();
            return false;
        }

        /// <summary>
        /// Valida um ComboBox obrigatório. Se nada estiver selecionado, avisa, coloca o foco nele e retorna false.
        /// </summary>
        protected static bool ValidarSelecao(ComboBox campo, string nomeDoCampo)
        {
            if (campo.SelectedIndex >= 0)
                return true;

            Mensagens.Aviso($"Selecione um valor no campo \"{nomeDoCampo}\".");
            campo.Focus();
            return false;
        }

        /// <summary>
        /// Deixa o ComboBox sem nada selecionado.
        /// </summary>
        /// <remarks>
        /// Em ComboBox com DataSource, depois que o usuário escolhe um item, o primeiro
        /// SelectedIndex = -1 volta sozinho para o primeiro item (comportamento conhecido do WinForms).
        /// Atribuir -1 duas vezes resolve.
        /// </remarks>
        protected static void LimparSelecao(ComboBox campo)
        {
            campo.SelectedIndex = -1;
            campo.SelectedIndex = -1;
        }

        /// <summary>
        /// Mostra um aviso, coloca o foco no campo e retorna false.
        /// Atalho para validações próprias: <c>if (...) return Invalido(txtCpf, "CPF inválido.");</c>
        /// </summary>
        protected static bool Invalido(Control campo, string mensagem)
        {
            Mensagens.Aviso(mensagem);
            campo.Focus();
            return false;
        }

        /// <summary>Retorna o texto sem espaços nas pontas, ou null se estiver vazio (para colunas que aceitam NULL).</summary>
        protected static string? TextoOuNulo(TextBox campo) =>
            string.IsNullOrWhiteSpace(campo.Text) ? null : campo.Text.Trim();

        /// <summary>
        /// Retorna só os dígitos do campo, ou null se não houver nenhum.
        /// Para CPF, CNPJ e CEP, que são gravados sem pontuação. Ex.: "123.456.789-01" → "12345678901".
        /// </summary>
        protected static string? DigitosOuNulo(TextBox campo)
        {
            string digitos = Validador.SomenteDigitos(campo.Text);
            return digitos.Length == 0 ? null : digitos;
        }

        #endregion
    }
}
