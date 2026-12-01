using MySql.Data.MySqlClient;
using papers_please.src.Util;

namespace papers_please.src.Forms.Cadastros
{
    /// <summary>
    /// Base de todas as telas de cadastro (CRUD).
    /// </summary>
    public partial class FrmCadastroBase : FrmBase
    {
        /// <summary>Evita reagir à seleção da grade enquanto ela está sendo recarregada.</summary>
        private bool _carregandoGrade;

        /// <summary>Próxima posição de coluna: as colunas aparecem na ordem em que são configuradas.</summary>
        private int _proximaColuna;

        /// <summary>
        /// Registro que está sendo editado (o objeto da linha selecionada na grade).
        /// </summary>
        protected object? RegistroSelecionado { get; private set; }

        /// <summary>True quando o usuário está criando um registro novo.</summary>
        protected bool ModoInclusao => RegistroSelecionado == null;

        public FrmCadastroBase()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (EmModoDesign)
                return;

            AtualizarGrade();
            IniciarNovoRegistro();
        }

        #region Pontos de extensão (sobrescrever nos formulários filhos)

        /// <summary>
        /// Busca os registros no banco. O retorno vira o DataSource da grade
        /// (normalmente um List do Model, ex.: List&lt;Category&gt;).
        /// </summary>
        protected virtual object CarregarRegistros(string busca, bool incluirInativos) =>
            throw new NotImplementedException($"{GetType().Name} deve sobrescrever CarregarRegistros.");

        /// <summary>Copia os dados do registro selecionado para os campos da tela.</summary>
        protected virtual void PreencherCampos(object registro) =>
            throw new NotImplementedException($"{GetType().Name} deve sobrescrever PreencherCampos.");

        /// <summary>Limpa os campos para um novo registro.</summary>
        protected virtual void LimparCampos() =>
            throw new NotImplementedException($"{GetType().Name} deve sobrescrever LimparCampos.");

        /// <summary>
        /// Valida os campos antes de salvar. Retorne false para cancelar o salvamento
        /// </summary>
        protected virtual bool ValidarCampos() => true;

        /// <summary>
        /// Grava no banco: INSERT se <see cref="ModoInclusao"/>, senão UPDATE.
        /// Erros do MySQL são tratados aqui na base.
        /// </summary>
        protected virtual void SalvarRegistro() =>
            throw new NotImplementedException($"{GetType().Name} deve sobrescrever SalvarRegistro.");

        /// <summary>Exclui o registro (no sistema, exclusão lógica: marca como inativo).</summary>
        protected virtual void ExcluirRegistro(object registro) =>
            throw new NotImplementedException($"{GetType().Name} deve sobrescrever ExcluirRegistro.");

        /// <summary>Ajusta títulos, larguras e visibilidade das colunas depois de carregar a grade.</summary>
        protected virtual void ConfigurarColunas() { }

        /// <summary>Texto usado na confirmação de exclusão. Ex.: a categoria "Papéis".</summary>
        protected virtual string DescreverRegistro(object registro) => "o registro selecionado";

        /// <summary>Campo que recebe o foco ao clicar em Novo.</summary>
        protected virtual Control? CampoInicial => null;

        /// <summary>
        /// Regras que impedem a exclusão (ex.: usuário excluindo a si mesmo).
        /// Avise o usuário e retorne false para cancelar, antes da confirmação.
        /// </summary>
        protected virtual bool PodeExcluir(object registro) => true;

        #endregion

        #region Fluxo do cadastro

        /// <summary>Recarrega a grade usando o texto da busca e o filtro de inativos.</summary>
        protected void AtualizarGrade()
        {
            try
            {
                _carregandoGrade = true;
                dgvRegistros.DataSource = CarregarRegistros(txtBuscar.Text.Trim(), chkMostrarInativos.Checked);
                _proximaColuna = 0;
                ConfigurarColunas();
                dgvRegistros.ClearSelection();
                dgvRegistros.CurrentCell = null;
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao carregar os registros:\n" + ex.Message);
            }
            finally
            {
                _carregandoGrade = false;
            }
        }

        /// <summary>Coloca a tela no modo de inclusão: sem seleção e campos limpos.</summary>
        protected void IniciarNovoRegistro()
        {
            RegistroSelecionado = null;
            dgvRegistros.ClearSelection();
            LimparCampos();
            AtualizarBotoes();
            CampoInicial?.Focus();
        }

        /// <summary>Habilita/desabilita botões conforme o modo (inclusão ou edição).</summary>
        protected virtual void AtualizarBotoes()
        {
            btnExcluir.Enabled = !ModoInclusao;
        }

        private void dgvRegistros_SelectionChanged(object? sender, EventArgs e)
        {
            if (_carregandoGrade || dgvRegistros.SelectedRows.Count == 0)
                return;

            var registro = dgvRegistros.SelectedRows[0].DataBoundItem;
            if (registro == null)
                return;

            RegistroSelecionado = registro;
            PreencherCampos(registro);
            AtualizarBotoes();
        }

        private void btnNovo_Click(object? sender, EventArgs e) => IniciarNovoRegistro();

        private void btnCancelar_Click(object? sender, EventArgs e) => IniciarNovoRegistro();

        private void btnSalvar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                bool eraInclusao = ModoInclusao;
                SalvarRegistro();
                Mensagens.Sucesso(eraInclusao ? "Registro incluído com sucesso." : "Registro alterado com sucesso.");
                AtualizarGrade();
                IniciarNovoRegistro();
            }
            catch (MySqlException ex) when (ex.Number == 1062) // ER_DUP_ENTRY: violou um UNIQUE
            {
                Mensagens.Aviso("Já existe um registro com esses dados.\nVerifique os campos que não podem se repetir.");
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao salvar no banco de dados:\n" + ex.Message);
            }
        }

        private void btnExcluir_Click(object? sender, EventArgs e)
        {
            if (RegistroSelecionado == null || !PodeExcluir(RegistroSelecionado))
                return;

            string pergunta = $"Deseja excluir {DescreverRegistro(RegistroSelecionado)}?\n\n" +
                              "O registro ficará inativo e continuará disponível no histórico.";
            if (!Mensagens.Confirmar(pergunta))
                return;

            try
            {
                ExcluirRegistro(RegistroSelecionado);
                Mensagens.Sucesso("Registro excluído com sucesso.");
                AtualizarGrade();
                IniciarNovoRegistro();
            }
            catch (MySqlException ex)
            {
                Mensagens.Erro("Erro ao excluir:\n" + ex.Message);
            }
        }

        private void txtBuscar_TextChanged(object? sender, EventArgs e) => AtualizarGrade();

        private void chkMostrarInativos_CheckedChanged(object? sender, EventArgs e) => AtualizarGrade();

        #endregion

        #region Ajudantes para os formulários filhos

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
        /// Deixa o ComboBox sem nada selecionado (para o LimparCampos).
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

        /// <summary>
        /// Configura uma coluna da grade pelo nome da propriedade do Model.
        /// peso = largura proporcional (as colunas preenchem a grade).
        /// formato = formato de exibição, ex.: "C2" (moeda) ou "dd/MM/yyyy"; números ficam alinhados à direita.
        /// As colunas aparecem na grade na ordem em que este método é chamado.
        /// </summary>
        protected void ConfigurarColuna(string propriedade, string titulo, float peso = 100, bool visivel = true,
                                        string? formato = null)
        {
            var coluna = dgvRegistros.Columns[propriedade];
            if (coluna == null)
                return;

            coluna.DisplayIndex = _proximaColuna++;
            coluna.HeaderText = titulo;
            coluna.FillWeight = peso;
            coluna.Visible = visivel;

            if (formato != null)
            {
                coluna.DefaultCellStyle.Format = formato;
                if (coluna.ValueType == typeof(decimal) || coluna.ValueType == typeof(int))
                    coluna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        /// <summary>Esconde várias colunas de uma vez (ex.: campos internos como PasswordHash).</summary>
        protected void OcultarColunas(params string[] propriedades)
        {
            foreach (var propriedade in propriedades)
            {
                var coluna = dgvRegistros.Columns[propriedade];
                if (coluna != null)
                    coluna.Visible = false;
            }
        }

        #endregion
    }
}
