namespace papers_please.src.Forms.Cadastros
{
    partial class FrmUsuarios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tblCampos = new TableLayoutPanel();
            lblCodigo = new Label();
            txtId = new TextBox();
            lblLogin = new Label();
            txtLogin = new TextBox();
            lblNome = new Label();
            txtNome = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPerfil = new Label();
            cboPerfil = new ComboBox();
            lblSenha = new Label();
            txtSenha = new TextBox();
            lblConfirmarSenha = new Label();
            txtConfirmarSenha = new TextBox();
            chkAtivo = new CheckBox();
            lblDicaSenha = new Label();
            grpDados.SuspendLayout();
            tblCampos.SuspendLayout();
            SuspendLayout();
            //
            // grpDados
            //
            grpDados.Controls.Add(tblCampos);
            grpDados.Size = new Size(800, 190);
            grpDados.Text = "Dados do usuário";
            //
            // tblCampos
            //
            tblCampos.ColumnCount = 4;
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.Controls.Add(lblCodigo, 0, 0);
            tblCampos.Controls.Add(txtId, 1, 0);
            tblCampos.Controls.Add(lblLogin, 2, 0);
            tblCampos.Controls.Add(txtLogin, 3, 0);
            tblCampos.Controls.Add(lblNome, 0, 1);
            tblCampos.Controls.Add(txtNome, 1, 1);
            tblCampos.Controls.Add(lblEmail, 0, 2);
            tblCampos.Controls.Add(txtEmail, 1, 2);
            tblCampos.Controls.Add(lblPerfil, 2, 2);
            tblCampos.Controls.Add(cboPerfil, 3, 2);
            tblCampos.Controls.Add(lblSenha, 0, 3);
            tblCampos.Controls.Add(txtSenha, 1, 3);
            tblCampos.Controls.Add(lblConfirmarSenha, 2, 3);
            tblCampos.Controls.Add(txtConfirmarSenha, 3, 3);
            tblCampos.Controls.Add(chkAtivo, 1, 4);
            tblCampos.Controls.Add(lblDicaSenha, 3, 4);
            tblCampos.Dock = DockStyle.Fill;
            tblCampos.Location = new Point(3, 19);
            tblCampos.Name = "tblCampos";
            tblCampos.RowCount = 5;
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.Size = new Size(794, 168);
            tblCampos.TabIndex = 0;
            //
            // lblCodigo
            //
            lblCodigo.Dock = DockStyle.Fill;
            lblCodigo.Name = "lblCodigo";
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            lblCodigo.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtId
            //
            txtId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.TabIndex = 0;
            txtId.TabStop = false;
            //
            // lblLogin
            //
            lblLogin.Dock = DockStyle.Fill;
            lblLogin.Name = "lblLogin";
            lblLogin.TabIndex = 0;
            lblLogin.Text = "Login*:";
            lblLogin.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtLogin
            //
            txtLogin.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtLogin.MaxLength = 50;
            txtLogin.Name = "txtLogin";
            txtLogin.TabIndex = 2;
            //
            // lblNome
            //
            lblNome.Dock = DockStyle.Fill;
            lblNome.Name = "lblNome";
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome*:";
            lblNome.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtNome
            //
            txtNome.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblCampos.SetColumnSpan(txtNome, 3);
            txtNome.MaxLength = 100;
            txtNome.Name = "txtNome";
            txtNome.TabIndex = 1;
            //
            // lblEmail
            //
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Name = "lblEmail";
            lblEmail.TabIndex = 0;
            lblEmail.Text = "E-mail:";
            lblEmail.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtEmail
            //
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.TabIndex = 3;
            //
            // lblPerfil
            //
            lblPerfil.Dock = DockStyle.Fill;
            lblPerfil.Name = "lblPerfil";
            lblPerfil.TabIndex = 0;
            lblPerfil.Text = "Perfil*:";
            lblPerfil.TextAlign = ContentAlignment.MiddleRight;
            //
            // cboPerfil
            //
            cboPerfil.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPerfil.Name = "cboPerfil";
            cboPerfil.TabIndex = 4;
            //
            // lblSenha
            //
            lblSenha.Dock = DockStyle.Fill;
            lblSenha.Name = "lblSenha";
            lblSenha.TabIndex = 0;
            lblSenha.Text = "Senha*:";
            lblSenha.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtSenha
            //
            txtSenha.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSenha.MaxLength = 50;
            txtSenha.Name = "txtSenha";
            txtSenha.TabIndex = 5;
            txtSenha.UseSystemPasswordChar = true;
            //
            // lblConfirmarSenha
            //
            lblConfirmarSenha.Dock = DockStyle.Fill;
            lblConfirmarSenha.Name = "lblConfirmarSenha";
            lblConfirmarSenha.TabIndex = 0;
            lblConfirmarSenha.Text = "Confirmar senha:";
            lblConfirmarSenha.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtConfirmarSenha
            //
            txtConfirmarSenha.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtConfirmarSenha.MaxLength = 50;
            txtConfirmarSenha.Name = "txtConfirmarSenha";
            txtConfirmarSenha.TabIndex = 6;
            txtConfirmarSenha.UseSystemPasswordChar = true;
            //
            // chkAtivo
            //
            chkAtivo.Anchor = AnchorStyles.Left;
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Name = "chkAtivo";
            chkAtivo.TabIndex = 7;
            chkAtivo.Text = "Ativo";
            chkAtivo.UseVisualStyleBackColor = true;
            //
            // lblDicaSenha
            //
            lblDicaSenha.Dock = DockStyle.Fill;
            lblDicaSenha.ForeColor = SystemColors.GrayText;
            lblDicaSenha.Name = "lblDicaSenha";
            lblDicaSenha.TabIndex = 0;
            lblDicaSenha.Text = "Mínimo de 6 caracteres.";
            lblDicaSenha.TextAlign = ContentAlignment.MiddleLeft;
            //
            // FrmUsuarios
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Name = "FrmUsuarios";
            Text = "Cadastro de usuários";
            grpDados.ResumeLayout(false);
            tblCampos.ResumeLayout(false);
            tblCampos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblCampos;
        private Label lblCodigo;
        private TextBox txtId;
        private Label lblLogin;
        private TextBox txtLogin;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPerfil;
        private ComboBox cboPerfil;
        private Label lblSenha;
        private TextBox txtSenha;
        private Label lblConfirmarSenha;
        private TextBox txtConfirmarSenha;
        private CheckBox chkAtivo;
        private Label lblDicaSenha;
    }
}
