namespace papers_please.src.Forms.Cadastros
{
    partial class FrmProdutos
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
            lblCategoria = new Label();
            lblNome = new Label();
            lblUnidade = new Label();
            lblCodBarras = new Label();
            lblPrecoCusto = new Label();
            lblEstoqueMin = new Label();
            lblDescricao = new Label();
            lblMarca = new Label();
            lblPrecoVenda = new Label();
            lblLocalizacao = new Label();
            chkAtivo = new CheckBox();
            txtId = new TextBox();
            txtNome = new TextBox();
            txtCodigoBarras = new TextBox();
            txtMarca = new TextBox();
            txtLocalizacao = new TextBox();
            txtDescricao = new TextBox();
            nudPrecoCusto = new NumericUpDown();
            nudEstoqueMin = new NumericUpDown();
            nudPrecoVenda = new NumericUpDown();
            cboCategoria = new ComboBox();
            cboUnidade = new ComboBox();
            grpDados.SuspendLayout();
            tblCampos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecoCusto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecoVenda).BeginInit();
            SuspendLayout();
            // 
            // grpDados
            // 
            grpDados.Controls.Add(tblCampos);
            grpDados.Size = new Size(800, 250);
            grpDados.Text = "Dados do produto";
            // 
            // tblCampos
            // 
            tblCampos.ColumnCount = 4;
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.Controls.Add(lblCodigo, 0, 0);
            tblCampos.Controls.Add(lblCategoria, 2, 0);
            tblCampos.Controls.Add(lblNome, 0, 1);
            tblCampos.Controls.Add(lblUnidade, 2, 1);
            tblCampos.Controls.Add(lblCodBarras, 0, 2);
            tblCampos.Controls.Add(lblPrecoCusto, 0, 3);
            tblCampos.Controls.Add(lblEstoqueMin, 0, 4);
            tblCampos.Controls.Add(lblDescricao, 0, 5);
            tblCampos.Controls.Add(lblMarca, 2, 2);
            tblCampos.Controls.Add(lblPrecoVenda, 2, 3);
            tblCampos.Controls.Add(lblLocalizacao, 2, 4);
            tblCampos.Controls.Add(chkAtivo, 1, 6);
            tblCampos.Controls.Add(txtId, 1, 0);
            tblCampos.Controls.Add(txtNome, 1, 1);
            tblCampos.Controls.Add(txtCodigoBarras, 1, 2);
            tblCampos.Controls.Add(txtMarca, 3, 2);
            tblCampos.Controls.Add(txtLocalizacao, 3, 4);
            tblCampos.Controls.Add(txtDescricao, 1, 5);
            tblCampos.Controls.Add(nudPrecoCusto, 1, 3);
            tblCampos.Controls.Add(nudEstoqueMin, 1, 4);
            tblCampos.Controls.Add(nudPrecoVenda, 3, 3);
            tblCampos.Controls.Add(cboCategoria, 3, 0);
            tblCampos.Controls.Add(cboUnidade, 3, 1);
            tblCampos.Dock = DockStyle.Fill;
            tblCampos.Location = new Point(5, 21);
            tblCampos.Name = "tblCampos";
            tblCampos.RowCount = 7;
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.Size = new Size(790, 224);
            tblCampos.TabIndex = 0;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Dock = DockStyle.Fill;
            lblCodigo.Location = new Point(3, 0);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(94, 30);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            lblCodigo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Dock = DockStyle.Fill;
            lblCategoria.Location = new Point(398, 0);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(94, 30);
            lblCategoria.TabIndex = 2;
            lblCategoria.Text = "Categoria*:";
            lblCategoria.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Dock = DockStyle.Fill;
            lblNome.Location = new Point(3, 30);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(94, 30);
            lblNome.TabIndex = 2;
            lblNome.Text = "Nome*:";
            lblNome.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblUnidade
            // 
            lblUnidade.AutoSize = true;
            lblUnidade.Dock = DockStyle.Fill;
            lblUnidade.Location = new Point(398, 30);
            lblUnidade.Name = "lblUnidade";
            lblUnidade.Size = new Size(94, 30);
            lblUnidade.TabIndex = 6;
            lblUnidade.Text = "Unidade*:";
            lblUnidade.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCodBarras
            // 
            lblCodBarras.AutoSize = true;
            lblCodBarras.Dock = DockStyle.Fill;
            lblCodBarras.Location = new Point(3, 60);
            lblCodBarras.Name = "lblCodBarras";
            lblCodBarras.Size = new Size(94, 30);
            lblCodBarras.TabIndex = 5;
            lblCodBarras.Text = "Cód. barras:";
            lblCodBarras.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPrecoCusto
            // 
            lblPrecoCusto.AutoSize = true;
            lblPrecoCusto.Dock = DockStyle.Fill;
            lblPrecoCusto.Location = new Point(3, 90);
            lblPrecoCusto.Name = "lblPrecoCusto";
            lblPrecoCusto.Size = new Size(94, 30);
            lblPrecoCusto.TabIndex = 7;
            lblPrecoCusto.Text = "Preço custo*:";
            lblPrecoCusto.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblEstoqueMin
            // 
            lblEstoqueMin.AutoSize = true;
            lblEstoqueMin.Dock = DockStyle.Fill;
            lblEstoqueMin.Location = new Point(3, 120);
            lblEstoqueMin.Name = "lblEstoqueMin";
            lblEstoqueMin.Size = new Size(94, 30);
            lblEstoqueMin.TabIndex = 9;
            lblEstoqueMin.Text = "Estoque mín.:";
            lblEstoqueMin.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDescricao
            // 
            lblDescricao.AutoSize = true;
            lblDescricao.Dock = DockStyle.Fill;
            lblDescricao.Location = new Point(3, 150);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(94, 30);
            lblDescricao.TabIndex = 9;
            lblDescricao.Text = "Descrição:";
            lblDescricao.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Dock = DockStyle.Fill;
            lblMarca.Location = new Point(398, 60);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(94, 30);
            lblMarca.TabIndex = 7;
            lblMarca.Text = "Marca:";
            lblMarca.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPrecoVenda
            // 
            lblPrecoVenda.AutoSize = true;
            lblPrecoVenda.Dock = DockStyle.Fill;
            lblPrecoVenda.Location = new Point(398, 90);
            lblPrecoVenda.Name = "lblPrecoVenda";
            lblPrecoVenda.Size = new Size(94, 30);
            lblPrecoVenda.TabIndex = 3;
            lblPrecoVenda.Text = "Preço venda*:";
            lblPrecoVenda.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLocalizacao
            // 
            lblLocalizacao.AutoSize = true;
            lblLocalizacao.Dock = DockStyle.Fill;
            lblLocalizacao.Location = new Point(398, 120);
            lblLocalizacao.Name = "lblLocalizacao";
            lblLocalizacao.Size = new Size(94, 30);
            lblLocalizacao.TabIndex = 10;
            lblLocalizacao.Text = "Localização:";
            lblLocalizacao.TextAlign = ContentAlignment.MiddleRight;
            // 
            // chkAtivo
            // 
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Location = new Point(103, 183);
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(54, 19);
            chkAtivo.TabIndex = 11;
            chkAtivo.Text = "Ativo";
            chkAtivo.UseVisualStyleBackColor = true;
            // 
            // txtId
            // 
            txtId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtId.Location = new Point(103, 3);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(289, 23);
            txtId.TabIndex = 0;
            txtId.TabStop = false;
            // 
            // txtNome
            // 
            txtNome.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNome.Location = new Point(103, 33);
            txtNome.MaxLength = 100;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(289, 23);
            txtNome.TabIndex = 2;
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCodigoBarras.Location = new Point(103, 63);
            txtCodigoBarras.MaxLength = 20;
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(289, 23);
            txtCodigoBarras.TabIndex = 4;
            // 
            // txtMarca
            // 
            txtMarca.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMarca.Location = new Point(498, 63);
            txtMarca.MaxLength = 60;
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(289, 23);
            txtMarca.TabIndex = 5;
            // 
            // txtLocalizacao
            // 
            txtLocalizacao.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtLocalizacao.Location = new Point(498, 123);
            txtLocalizacao.MaxLength = 30;
            txtLocalizacao.Name = "txtLocalizacao";
            txtLocalizacao.Size = new Size(289, 23);
            txtLocalizacao.TabIndex = 9;
            // 
            // txtDescricao
            // 
            txtDescricao.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblCampos.SetColumnSpan(txtDescricao, 3);
            txtDescricao.Location = new Point(103, 153);
            txtDescricao.MaxLength = 255;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(684, 23);
            txtDescricao.TabIndex = 10;
            // 
            // nudPrecoCusto
            // 
            nudPrecoCusto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudPrecoCusto.DecimalPlaces = 2;
            nudPrecoCusto.Location = new Point(103, 93);
            nudPrecoCusto.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudPrecoCusto.Name = "nudPrecoCusto";
            nudPrecoCusto.Size = new Size(289, 23);
            nudPrecoCusto.TabIndex = 6;
            nudPrecoCusto.ThousandsSeparator = true;
            // 
            // nudEstoqueMin
            // 
            nudEstoqueMin.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudEstoqueMin.Location = new Point(103, 123);
            nudEstoqueMin.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudEstoqueMin.Name = "nudEstoqueMin";
            nudEstoqueMin.Size = new Size(289, 23);
            nudEstoqueMin.TabIndex = 8;
            nudEstoqueMin.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // nudPrecoVenda
            // 
            nudPrecoVenda.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudPrecoVenda.DecimalPlaces = 2;
            nudPrecoVenda.Location = new Point(498, 93);
            nudPrecoVenda.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudPrecoVenda.Name = "nudPrecoVenda";
            nudPrecoVenda.Size = new Size(289, 23);
            nudPrecoVenda.TabIndex = 7;
            nudPrecoVenda.ThousandsSeparator = true;
            // 
            // cboCategoria
            // 
            cboCategoria.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(498, 3);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(289, 23);
            cboCategoria.TabIndex = 1;
            // 
            // cboUnidade
            // 
            cboUnidade.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboUnidade.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnidade.FormattingEnabled = true;
            cboUnidade.Items.AddRange(new object[] { "UN", "CX", "PCT", "RESMA" });
            cboUnidade.Location = new Point(498, 33);
            cboUnidade.Name = "cboUnidade";
            cboUnidade.Size = new Size(289, 23);
            cboUnidade.TabIndex = 3;
            // 
            // FrmProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "FrmProdutos";
            Text = "Cadastro de produtos";
            grpDados.ResumeLayout(false);
            tblCampos.ResumeLayout(false);
            tblCampos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecoCusto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecoVenda).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblCampos;
        private Label lblCodigo;
        private Label lblCategoria;
        private Label lblNome;
        private Label lblUnidade;
        private Label lblCodBarras;
        private Label lblPrecoCusto;
        private Label lblEstoqueMin;
        private Label lblDescricao;
        private Label lblMarca;
        private Label lblPrecoVenda;
        private Label lblLocalizacao;
        private CheckBox chkAtivo;
        private TextBox txtId;
        private TextBox txtNome;
        private TextBox txtCodigoBarras;
        private TextBox txtMarca;
        private TextBox txtLocalizacao;
        private TextBox txtDescricao;
        private NumericUpDown nudPrecoCusto;
        private NumericUpDown nudEstoqueMin;
        private NumericUpDown nudPrecoVenda;
        private ComboBox cboCategoria;
        private ComboBox cboUnidade;
    }
}