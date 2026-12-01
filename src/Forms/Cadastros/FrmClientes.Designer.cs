namespace papers_please.src.Forms.Cadastros
{
    partial class FrmClientes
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
            lblCpf = new Label();
            txtCpf = new TextBox();
            lblNome = new Label();
            txtNome = new TextBox();
            lblTelefone = new Label();
            txtTelefone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblEndereco = new Label();
            txtEndereco = new TextBox();
            lblCidade = new Label();
            txtCidade = new TextBox();
            lblUf = new Label();
            cboUf = new ComboBox();
            lblCep = new Label();
            txtCep = new TextBox();
            chkAtivo = new CheckBox();
            grpDados.SuspendLayout();
            tblCampos.SuspendLayout();
            SuspendLayout();
            //
            // grpDados
            //
            grpDados.Controls.Add(tblCampos);
            grpDados.Size = new Size(800, 220);
            grpDados.Text = "Dados do cliente";
            //
            // tblCampos
            //
            tblCampos.ColumnCount = 4;
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.Controls.Add(lblCodigo, 0, 0);
            tblCampos.Controls.Add(txtId, 1, 0);
            tblCampos.Controls.Add(lblCpf, 2, 0);
            tblCampos.Controls.Add(txtCpf, 3, 0);
            tblCampos.Controls.Add(lblNome, 0, 1);
            tblCampos.Controls.Add(txtNome, 1, 1);
            tblCampos.Controls.Add(lblTelefone, 0, 2);
            tblCampos.Controls.Add(txtTelefone, 1, 2);
            tblCampos.Controls.Add(lblEmail, 2, 2);
            tblCampos.Controls.Add(txtEmail, 3, 2);
            tblCampos.Controls.Add(lblEndereco, 0, 3);
            tblCampos.Controls.Add(txtEndereco, 1, 3);
            tblCampos.Controls.Add(lblCidade, 0, 4);
            tblCampos.Controls.Add(txtCidade, 1, 4);
            tblCampos.Controls.Add(lblUf, 2, 4);
            tblCampos.Controls.Add(cboUf, 3, 4);
            tblCampos.Controls.Add(lblCep, 0, 5);
            tblCampos.Controls.Add(txtCep, 1, 5);
            tblCampos.Controls.Add(chkAtivo, 3, 5);
            tblCampos.Dock = DockStyle.Fill;
            tblCampos.Location = new Point(3, 19);
            tblCampos.Name = "tblCampos";
            tblCampos.RowCount = 6;
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.Size = new Size(794, 198);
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
            // lblCpf
            //
            lblCpf.Dock = DockStyle.Fill;
            lblCpf.Name = "lblCpf";
            lblCpf.TabIndex = 0;
            lblCpf.Text = "CPF:";
            lblCpf.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtCpf
            //
            txtCpf.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCpf.MaxLength = 14;
            txtCpf.Name = "txtCpf";
            txtCpf.PlaceholderText = "Somente números ou 000.000.000-00";
            txtCpf.TabIndex = 2;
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
            // lblTelefone
            //
            lblTelefone.Dock = DockStyle.Fill;
            lblTelefone.Name = "lblTelefone";
            lblTelefone.TabIndex = 0;
            lblTelefone.Text = "Telefone:";
            lblTelefone.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtTelefone
            //
            txtTelefone.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTelefone.MaxLength = 20;
            txtTelefone.Name = "txtTelefone";
            txtTelefone.PlaceholderText = "(11) 91234-5678";
            txtTelefone.TabIndex = 3;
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
            txtEmail.MaxLength = 255;
            txtEmail.Name = "txtEmail";
            txtEmail.TabIndex = 4;
            //
            // lblEndereco
            //
            lblEndereco.Dock = DockStyle.Fill;
            lblEndereco.Name = "lblEndereco";
            lblEndereco.TabIndex = 0;
            lblEndereco.Text = "Endereço:";
            lblEndereco.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtEndereco
            //
            txtEndereco.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblCampos.SetColumnSpan(txtEndereco, 3);
            txtEndereco.MaxLength = 150;
            txtEndereco.Name = "txtEndereco";
            txtEndereco.PlaceholderText = "Rua, número e complemento";
            txtEndereco.TabIndex = 5;
            //
            // lblCidade
            //
            lblCidade.Dock = DockStyle.Fill;
            lblCidade.Name = "lblCidade";
            lblCidade.TabIndex = 0;
            lblCidade.Text = "Cidade:";
            lblCidade.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtCidade
            //
            txtCidade.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCidade.MaxLength = 60;
            txtCidade.Name = "txtCidade";
            txtCidade.TabIndex = 6;
            //
            // lblUf
            //
            lblUf.Dock = DockStyle.Fill;
            lblUf.Name = "lblUf";
            lblUf.TabIndex = 0;
            lblUf.Text = "UF:";
            lblUf.TextAlign = ContentAlignment.MiddleRight;
            //
            // cboUf
            //
            cboUf.Anchor = AnchorStyles.Left;
            cboUf.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUf.Items.AddRange(new object[] { "AC", "AL", "AM", "AP", "BA", "CE", "DF", "ES", "GO", "MA", "MG", "MS", "MT", "PA", "PB", "PE", "PI", "PR", "RJ", "RN", "RO", "RR", "RS", "SC", "SE", "SP", "TO" });
            cboUf.Name = "cboUf";
            cboUf.Size = new Size(70, 23);
            cboUf.TabIndex = 7;
            //
            // lblCep
            //
            lblCep.Dock = DockStyle.Fill;
            lblCep.Name = "lblCep";
            lblCep.TabIndex = 0;
            lblCep.Text = "CEP:";
            lblCep.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtCep
            //
            txtCep.Anchor = AnchorStyles.Left;
            txtCep.MaxLength = 9;
            txtCep.Name = "txtCep";
            txtCep.PlaceholderText = "00000-000";
            txtCep.Size = new Size(110, 23);
            txtCep.TabIndex = 8;
            //
            // chkAtivo
            //
            chkAtivo.Anchor = AnchorStyles.Left;
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Name = "chkAtivo";
            chkAtivo.TabIndex = 9;
            chkAtivo.Text = "Ativo";
            chkAtivo.UseVisualStyleBackColor = true;
            //
            // FrmClientes
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Name = "FrmClientes";
            Text = "Cadastro de clientes";
            grpDados.ResumeLayout(false);
            tblCampos.ResumeLayout(false);
            tblCampos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblCampos;
        private Label lblCodigo;
        private TextBox txtId;
        private Label lblCpf;
        private TextBox txtCpf;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblTelefone;
        private TextBox txtTelefone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblEndereco;
        private TextBox txtEndereco;
        private Label lblCidade;
        private TextBox txtCidade;
        private Label lblUf;
        private ComboBox cboUf;
        private Label lblCep;
        private TextBox txtCep;
        private CheckBox chkAtivo;
    }
}
