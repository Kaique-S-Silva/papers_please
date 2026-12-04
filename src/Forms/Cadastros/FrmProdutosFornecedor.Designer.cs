namespace papers_please.src.Forms.Cadastros
{
    partial class FrmProdutosFornecedor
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
            grpVinculo = new GroupBox();
            tblCampos = new TableLayoutPanel();
            lblProduto = new Label();
            cboProduto = new ComboBox();
            lblCodigoFornecedor = new Label();
            txtCodigoFornecedor = new TextBox();
            lblCusto = new Label();
            nudCusto = new NumericUpDown();
            lblPrazo = new Label();
            nudPrazo = new NumericUpDown();
            lblDica = new Label();
            flpBotoes = new FlowLayoutPanel();
            btnNovo = new Button();
            btnSalvar = new Button();
            btnRemover = new Button();
            btnFechar = new Button();
            dgvProdutos = new DataGridView();
            grpVinculo.SuspendLayout();
            tblCampos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCusto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrazo).BeginInit();
            flpBotoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            //
            // grpVinculo
            //
            grpVinculo.Controls.Add(tblCampos);
            grpVinculo.Dock = DockStyle.Top;
            grpVinculo.Location = new Point(0, 0);
            grpVinculo.Name = "grpVinculo";
            grpVinculo.Size = new Size(760, 125);
            grpVinculo.TabIndex = 0;
            grpVinculo.TabStop = false;
            grpVinculo.Text = "Produto fornecido";
            //
            // tblCampos
            //
            tblCampos.ColumnCount = 4;
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.Controls.Add(lblProduto, 0, 0);
            tblCampos.Controls.Add(cboProduto, 1, 0);
            tblCampos.Controls.Add(lblCodigoFornecedor, 0, 1);
            tblCampos.Controls.Add(txtCodigoFornecedor, 1, 1);
            tblCampos.Controls.Add(lblCusto, 2, 1);
            tblCampos.Controls.Add(nudCusto, 3, 1);
            tblCampos.Controls.Add(lblPrazo, 0, 2);
            tblCampos.Controls.Add(nudPrazo, 1, 2);
            tblCampos.Controls.Add(lblDica, 2, 2);
            tblCampos.Dock = DockStyle.Fill;
            tblCampos.Location = new Point(3, 19);
            tblCampos.Name = "tblCampos";
            tblCampos.RowCount = 3;
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.Size = new Size(754, 103);
            tblCampos.TabIndex = 0;
            //
            // lblProduto
            //
            lblProduto.Dock = DockStyle.Fill;
            lblProduto.Name = "lblProduto";
            lblProduto.TabIndex = 0;
            lblProduto.Text = "Produto*:";
            lblProduto.TextAlign = ContentAlignment.MiddleRight;
            //
            // cboProduto
            //
            cboProduto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblCampos.SetColumnSpan(cboProduto, 3);
            cboProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduto.Name = "cboProduto";
            cboProduto.TabIndex = 0;
            //
            // lblCodigoFornecedor
            //
            lblCodigoFornecedor.Dock = DockStyle.Fill;
            lblCodigoFornecedor.Name = "lblCodigoFornecedor";
            lblCodigoFornecedor.TabIndex = 0;
            lblCodigoFornecedor.Text = "Cód. no fornec.:";
            lblCodigoFornecedor.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtCodigoFornecedor
            //
            txtCodigoFornecedor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCodigoFornecedor.MaxLength = 30;
            txtCodigoFornecedor.Name = "txtCodigoFornecedor";
            txtCodigoFornecedor.PlaceholderText = "Código do produto no catálogo dele";
            txtCodigoFornecedor.TabIndex = 1;
            //
            // lblCusto
            //
            lblCusto.Dock = DockStyle.Fill;
            lblCusto.Name = "lblCusto";
            lblCusto.TabIndex = 0;
            lblCusto.Text = "Custo:";
            lblCusto.TextAlign = ContentAlignment.MiddleRight;
            //
            // nudCusto
            //
            nudCusto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudCusto.DecimalPlaces = 2;
            nudCusto.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudCusto.Name = "nudCusto";
            nudCusto.TabIndex = 2;
            nudCusto.ThousandsSeparator = true;
            //
            // lblPrazo
            //
            lblPrazo.Dock = DockStyle.Fill;
            lblPrazo.Name = "lblPrazo";
            lblPrazo.TabIndex = 0;
            lblPrazo.Text = "Prazo (dias):";
            lblPrazo.TextAlign = ContentAlignment.MiddleRight;
            //
            // nudPrazo
            //
            nudPrazo.Anchor = AnchorStyles.Left;
            nudPrazo.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            nudPrazo.Name = "nudPrazo";
            nudPrazo.Size = new Size(80, 23);
            nudPrazo.TabIndex = 3;
            //
            // lblDica
            //
            tblCampos.SetColumnSpan(lblDica, 2);
            lblDica.Dock = DockStyle.Fill;
            lblDica.ForeColor = SystemColors.GrayText;
            lblDica.Name = "lblDica";
            lblDica.TabIndex = 0;
            lblDica.Text = "Custo ou prazo em 0 = não informado.";
            lblDica.TextAlign = ContentAlignment.MiddleLeft;
            //
            // flpBotoes
            //
            flpBotoes.Controls.Add(btnNovo);
            flpBotoes.Controls.Add(btnSalvar);
            flpBotoes.Controls.Add(btnRemover);
            flpBotoes.Controls.Add(btnFechar);
            flpBotoes.Dock = DockStyle.Top;
            flpBotoes.Location = new Point(0, 125);
            flpBotoes.Name = "flpBotoes";
            flpBotoes.Padding = new Padding(5);
            flpBotoes.Size = new Size(760, 42);
            flpBotoes.TabIndex = 1;
            flpBotoes.WrapContents = false;
            //
            // btnNovo
            //
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(90, 28);
            btnNovo.TabIndex = 0;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            //
            // btnSalvar
            //
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(90, 28);
            btnSalvar.TabIndex = 1;
            btnSalvar.Tag = "primario";
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            //
            // btnRemover
            //
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(90, 28);
            btnRemover.TabIndex = 2;
            btnRemover.Tag = "perigo";
            btnRemover.Text = "Remover";
            btnRemover.UseVisualStyleBackColor = true;
            btnRemover.Click += btnRemover_Click;
            //
            // btnFechar
            //
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(90, 28);
            btnFechar.TabIndex = 3;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            //
            // dgvProdutos
            //
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Dock = DockStyle.Fill;
            dgvProdutos.Location = new Point(0, 167);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.Size = new Size(760, 313);
            dgvProdutos.TabIndex = 2;
            dgvProdutos.SelectionChanged += dgvProdutos_SelectionChanged;
            //
            // FrmProdutosFornecedor
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnFechar;
            ClientSize = new Size(760, 480);
            Controls.Add(dgvProdutos);
            Controls.Add(flpBotoes);
            Controls.Add(grpVinculo);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(640, 400);
            Name = "FrmProdutosFornecedor";
            ShowInTaskbar = false;
            Text = "Produtos do fornecedor";
            grpVinculo.ResumeLayout(false);
            tblCampos.ResumeLayout(false);
            tblCampos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCusto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrazo).EndInit();
            flpBotoes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpVinculo;
        private TableLayoutPanel tblCampos;
        private Label lblProduto;
        private ComboBox cboProduto;
        private Label lblCodigoFornecedor;
        private TextBox txtCodigoFornecedor;
        private Label lblCusto;
        private NumericUpDown nudCusto;
        private Label lblPrazo;
        private NumericUpDown nudPrazo;
        private Label lblDica;
        private FlowLayoutPanel flpBotoes;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnRemover;
        private Button btnFechar;
        private DataGridView dgvProdutos;
    }
}
