namespace papers_please.src.Forms.Cadastros
{
    partial class FrmFornecedores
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
            lblCnpj = new Label();
            txtCnpj = new TextBox();
            lblRazaoSocial = new Label();
            txtRazaoSocial = new TextBox();
            lblNomeFantasia = new Label();
            txtNomeFantasia = new TextBox();
            lblContato = new Label();
            txtContato = new TextBox();
            lblTelefone = new Label();
            txtTelefone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblEndereco = new Label();
            txtEndereco = new TextBox();
            chkAtivo = new CheckBox();
            btnProdutos = new Button();
            grpDados.SuspendLayout();
            tblCampos.SuspendLayout();
            SuspendLayout();
            //
            // grpDados
            //
            grpDados.Controls.Add(tblCampos);
            grpDados.Size = new Size(800, 220);
            grpDados.Text = "Dados do fornecedor";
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
            tblCampos.Controls.Add(lblCnpj, 2, 0);
            tblCampos.Controls.Add(txtCnpj, 3, 0);
            tblCampos.Controls.Add(lblRazaoSocial, 0, 1);
            tblCampos.Controls.Add(txtRazaoSocial, 1, 1);
            tblCampos.Controls.Add(lblNomeFantasia, 0, 2);
            tblCampos.Controls.Add(txtNomeFantasia, 1, 2);
            tblCampos.Controls.Add(lblContato, 2, 2);
            tblCampos.Controls.Add(txtContato, 3, 2);
            tblCampos.Controls.Add(lblTelefone, 0, 3);
            tblCampos.Controls.Add(txtTelefone, 1, 3);
            tblCampos.Controls.Add(lblEmail, 2, 3);
            tblCampos.Controls.Add(txtEmail, 3, 3);
            tblCampos.Controls.Add(lblEndereco, 0, 4);
            tblCampos.Controls.Add(txtEndereco, 1, 4);
            tblCampos.Controls.Add(chkAtivo, 1, 5);
            tblCampos.Controls.Add(btnProdutos, 3, 5);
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
            // lblCnpj
            //
            lblCnpj.Dock = DockStyle.Fill;
            lblCnpj.Name = "lblCnpj";
            lblCnpj.TabIndex = 0;
            lblCnpj.Text = "CNPJ*:";
            lblCnpj.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtCnpj
            //
            txtCnpj.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCnpj.MaxLength = 18;
            txtCnpj.Name = "txtCnpj";
            txtCnpj.PlaceholderText = "Somente números ou 00.000.000/0000-00";
            txtCnpj.TabIndex = 2;
            //
            // lblRazaoSocial
            //
            lblRazaoSocial.Dock = DockStyle.Fill;
            lblRazaoSocial.Name = "lblRazaoSocial";
            lblRazaoSocial.TabIndex = 0;
            lblRazaoSocial.Text = "Razão social*:";
            lblRazaoSocial.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtRazaoSocial
            //
            txtRazaoSocial.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblCampos.SetColumnSpan(txtRazaoSocial, 3);
            txtRazaoSocial.MaxLength = 120;
            txtRazaoSocial.Name = "txtRazaoSocial";
            txtRazaoSocial.TabIndex = 1;
            //
            // lblNomeFantasia
            //
            lblNomeFantasia.Dock = DockStyle.Fill;
            lblNomeFantasia.Name = "lblNomeFantasia";
            lblNomeFantasia.TabIndex = 0;
            lblNomeFantasia.Text = "Nome fantasia:";
            lblNomeFantasia.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtNomeFantasia
            //
            txtNomeFantasia.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNomeFantasia.MaxLength = 100;
            txtNomeFantasia.Name = "txtNomeFantasia";
            txtNomeFantasia.TabIndex = 3;
            //
            // lblContato
            //
            lblContato.Dock = DockStyle.Fill;
            lblContato.Name = "lblContato";
            lblContato.TabIndex = 0;
            lblContato.Text = "Contato:";
            lblContato.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtContato
            //
            txtContato.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtContato.MaxLength = 100;
            txtContato.Name = "txtContato";
            txtContato.PlaceholderText = "Nome do vendedor/representante";
            txtContato.TabIndex = 4;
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
            txtTelefone.PlaceholderText = "(11) 3000-1000";
            txtTelefone.TabIndex = 5;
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
            txtEmail.TabIndex = 6;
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
            txtEndereco.PlaceholderText = "Rua, número - Cidade/UF";
            txtEndereco.TabIndex = 7;
            //
            // chkAtivo
            //
            chkAtivo.Anchor = AnchorStyles.Left;
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Name = "chkAtivo";
            chkAtivo.TabIndex = 8;
            chkAtivo.Text = "Ativo";
            chkAtivo.UseVisualStyleBackColor = true;
            //
            // btnProdutos
            //
            btnProdutos.Anchor = AnchorStyles.Left;
            btnProdutos.Name = "btnProdutos";
            btnProdutos.Size = new Size(90, 28);
            btnProdutos.TabIndex = 9;
            btnProdutos.Text = "Produtos...";
            btnProdutos.UseVisualStyleBackColor = true;
            btnProdutos.Click += btnProdutos_Click;
            //
            // FrmFornecedores
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Name = "FrmFornecedores";
            Text = "Cadastro de fornecedores";
            grpDados.ResumeLayout(false);
            tblCampos.ResumeLayout(false);
            tblCampos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblCampos;
        private Label lblCodigo;
        private TextBox txtId;
        private Label lblCnpj;
        private TextBox txtCnpj;
        private Label lblRazaoSocial;
        private TextBox txtRazaoSocial;
        private Label lblNomeFantasia;
        private TextBox txtNomeFantasia;
        private Label lblContato;
        private TextBox txtContato;
        private Label lblTelefone;
        private TextBox txtTelefone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblEndereco;
        private TextBox txtEndereco;
        private CheckBox chkAtivo;
        private Button btnProdutos;
    }
}
