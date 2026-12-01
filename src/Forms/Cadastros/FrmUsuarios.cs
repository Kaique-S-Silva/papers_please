using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Cadastros
{
    /// <summary>
    /// Cadastro de usuários do sistema (acesso restrito ao perfil ADMIN pelo menu).
    /// Botões, busca, grade e fluxo vêm de <see cref="FrmCadastroBase"/>;
    /// </summary>
    public partial class FrmUsuarios : FrmCadastroBase
    {
        private readonly UserDAO _dao = new();

        private const int TamanhoMinimoSenha = 6;

        private static readonly Dictionary<UserRole, string> NomesPerfil = new()
        {
            [UserRole.ADMIN] = "Administrador",
            [UserRole.SALESPERSON] = "Vendedor",
            [UserRole.STOCK_CLERK] = "Estoquista"
        };

        private sealed record OpcaoPerfil(UserRole Valor, string Texto);

        public FrmUsuarios()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            cboPerfil.DisplayMember = nameof(OpcaoPerfil.Texto);
            cboPerfil.ValueMember = nameof(OpcaoPerfil.Valor);
            cboPerfil.DataSource = NomesPerfil.Select(p => new OpcaoPerfil(p.Key, p.Value)).ToList();

            dgvRegistros.CellFormatting += dgvRegistros_CellFormatting;

            base.OnLoad(e);
        }

        private void dgvRegistros_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRegistros.Columns[e.ColumnIndex].DataPropertyName == nameof(User.Role) &&
                e.Value is UserRole perfil)
            {
                e.Value = NomesPerfil[perfil];
                e.FormattingApplied = true;
            }
        }

        private static int IdUsuarioLogado => Session.CurrentUser?.UserId ?? 0;

        protected override Control? CampoInicial => txtNome;

        protected override object CarregarRegistros(string busca, bool incluirInativos) =>
            _dao.SearchUsers(busca, incluirInativos);

        protected override void ConfigurarColunas()
        {
            ConfigurarColuna(nameof(User.UserId), "Código", peso: 15);
            ConfigurarColuna(nameof(User.FullName), "Nome", peso: 55);
            ConfigurarColuna(nameof(User.Username), "Login", peso: 25);
            ConfigurarColuna(nameof(User.Email), "E-mail", peso: 45);
            ConfigurarColuna(nameof(User.Role), "Perfil", peso: 22);
            ConfigurarColuna(nameof(User.LastLoginAt), "Último acesso", peso: 28, formato: "dd/MM/yyyy HH:mm");
            ConfigurarColuna(nameof(User.IsActive), "Ativo", peso: 10);
            OcultarColunas(nameof(User.PasswordHash), nameof(User.CreatedAt));
        }

        protected override void PreencherCampos(object registro)
        {
            var usuario = (User)registro;
            txtId.Text = usuario.UserId.ToString();
            txtNome.Text = usuario.FullName;
            txtLogin.Text = usuario.Username;
            txtEmail.Text = usuario.Email ?? string.Empty;
            cboPerfil.SelectedValue = usuario.Role;
            chkAtivo.Checked = usuario.IsActive;

            txtSenha.Clear();
            txtConfirmarSenha.Clear();
            lblSenha.Text = "Nova senha:";
            lblDicaSenha.Text = "Deixe em branco para manter a senha atual.";
        }

        protected override void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtLogin.Clear();
            txtEmail.Clear();
            LimparSelecao(cboPerfil);
            chkAtivo.Checked = true;
            txtSenha.Clear();
            txtConfirmarSenha.Clear();
            lblSenha.Text = "Senha*:";
            lblDicaSenha.Text = $"Mínimo de {TamanhoMinimoSenha} caracteres.";
        }

        protected override bool ValidarCampos()
        {
            if (!ValidarObrigatorio(txtNome, "Nome") ||
                !ValidarObrigatorio(txtLogin, "Login") ||
                !ValidarSelecao(cboPerfil, "Perfil"))
                return false;

            if (txtLogin.Text.Trim().Contains(' '))
                return Invalido(txtLogin, "O login não pode ter espaços.");

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !Validador.EmailValido(txtEmail.Text))
                return Invalido(txtEmail, "E-mail inválido. Ex.: nome@papelaria.com");

            bool trocarSenha = ModoInclusao || txtSenha.Text.Length > 0;
            if (trocarSenha)
            {
                if (txtSenha.Text.Length < TamanhoMinimoSenha)
                    return Invalido(txtSenha, $"A senha deve ter pelo menos {TamanhoMinimoSenha} caracteres.");

                if (txtSenha.Text != txtConfirmarSenha.Text)
                    return Invalido(txtConfirmarSenha, "A confirmação não confere com a senha.");
            }

            if (RegistroSelecionado is User usuario && usuario.UserId == IdUsuarioLogado)
            {
                if (!chkAtivo.Checked)
                    return Invalido(chkAtivo, "Você não pode desativar o seu próprio usuário.");

                if (usuario.Role == UserRole.ADMIN && (UserRole)cboPerfil.SelectedValue! != UserRole.ADMIN)
                    return Invalido(cboPerfil, "Você não pode remover o seu próprio perfil de administrador.");
            }

            return true;
        }

        protected override void SalvarRegistro()
        {
            var usuario = new User
            {
                UserId = (RegistroSelecionado as User)?.UserId ?? 0,
                FullName = txtNome.Text.Trim(),
                Username = txtLogin.Text.Trim(),
                Email = TextoOuNulo(txtEmail),
                Role = (UserRole)cboPerfil.SelectedValue!,
                IsActive = chkAtivo.Checked
            };

            string? novoHash = txtSenha.Text.Length > 0 ? PasswordHelper.HashPassword(txtSenha.Text) : null;

            if (ModoInclusao)
            {
                usuario.PasswordHash = novoHash!;
                _dao.InsertUser(usuario);
            }
            else
            {
                _dao.UpdateUser(usuario);
                if (novoHash != null)
                    _dao.ChangePassword(usuario.UserId, novoHash);
            }
        }

        protected override bool PodeExcluir(object registro)
        {
            if (((User)registro).UserId == IdUsuarioLogado)
            {
                Mensagens.Aviso("Você não pode excluir o seu próprio usuário.");
                return false;
            }
            return true;
        }

        protected override void ExcluirRegistro(object registro) =>
            _dao.SetUserActive(((User)registro).UserId, false);

        protected override string DescreverRegistro(object registro) =>
            $"o usuário \"{((User)registro).Username}\"";
    }
}
