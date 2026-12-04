namespace papers_please.src.Forms.Cadastros
{
    partial class FrmProdutosPromocao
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
            grpItem = new GroupBox();
            tblCampos = new TableLayoutPanel();
            lblProduto = new Label();
            cboProduto = new ComboBox();
            lblPreco = new Label();
            lblPrecoValor = new Label();
            lblDesconto = new Label();
            nudDesconto = new NumericUpDown();
            lblPromocional = new Label();
            lblPromocionalValor = new Label();
            flpBotoes = new FlowLayoutPanel();
            btnNovo = new Button();
            btnSalvar = new Button();
            btnRemover = new Button();
            btnFechar = new Button();
            dgvProdutos = new DataGridView();
            grpItem.SuspendLayout();
            tblCampos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDesconto).BeginInit();
            flpBotoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            //
            // grpItem
            //
            grpItem.Controls.Add(tblCampos);
            grpItem.Dock = DockStyle.Top;
            grpItem.Location = new Point(0, 0);
            grpItem.Name = "grpItem";
            grpItem.Size = new Size(760, 95);
            grpItem.TabIndex = 0;
            grpItem.TabStop = false;
            grpItem.Text = "Produto em promoção";
            //
            // tblCampos
            //
            tblCampos.ColumnCount = 4;
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.Controls.Add(lblProduto, 0, 0);
            tblCampos.Controls.Add(cboProduto, 1, 0);
            tblCampos.Controls.Add(lblPreco, 2, 0);
            tblCampos.Controls.Add(lblPrecoValor, 3, 0);
            tblCampos.Controls.Add(lblDesconto, 0, 1);
            tblCampos.Controls.Add(nudDesconto, 1, 1);
            tblCampos.Controls.Add(lblPromocional, 2, 1);
            tblCampos.Controls.Add(lblPromocionalValor, 3, 1);
            tblCampos.Dock = DockStyle.Fill;
            tblCampos.Location = new Point(3, 19);
            tblCampos.Name = "tblCampos";
            tblCampos.RowCount = 2;
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.Size = new Size(754, 73);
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
            cboProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduto.Name = "cboProduto";
            cboProduto.TabIndex = 0;
            cboProduto.SelectedIndexChanged += cboProduto_SelectedIndexChanged;
            //
            // lblPreco
            //
            lblPreco.Dock = DockStyle.Fill;
            lblPreco.Name = "lblPreco";
            lblPreco.TabIndex = 0;
            lblPreco.Text = "Preço atual:";
            lblPreco.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblPrecoValor
            //
            lblPrecoValor.Dock = DockStyle.Fill;
            lblPrecoValor.Name = "lblPrecoValor";
            lblPrecoValor.TabIndex = 0;
            lblPrecoValor.Text = "-";
            lblPrecoValor.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblDesconto
            //
            lblDesconto.Dock = DockStyle.Fill;
            lblDesconto.Name = "lblDesconto";
            lblDesconto.TabIndex = 0;
            lblDesconto.Text = "Desconto (%)*:";
            lblDesconto.TextAlign = ContentAlignment.MiddleRight;
            //
            // nudDesconto
            //
            nudDesconto.Anchor = AnchorStyles.Left;
            nudDesconto.DecimalPlaces = 2;
            nudDesconto.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudDesconto.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudDesconto.Name = "nudDesconto";
            nudDesconto.Size = new Size(90, 23);
            nudDesconto.TabIndex = 1;
            nudDesconto.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nudDesconto.ValueChanged += nudDesconto_ValueChanged;
            //
            // lblPromocional
            //
            lblPromocional.Dock = DockStyle.Fill;
            lblPromocional.Name = "lblPromocional";
            lblPromocional.TabIndex = 0;
            lblPromocional.Text = "Preço promocional:";
            lblPromocional.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblPromocionalValor
            //
            lblPromocionalValor.Dock = DockStyle.Fill;
            lblPromocionalValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPromocionalValor.Name = "lblPromocionalValor";
            lblPromocionalValor.TabIndex = 0;
            lblPromocionalValor.Text = "-";
            lblPromocionalValor.TextAlign = ContentAlignment.MiddleLeft;
            //
            // flpBotoes
            //
            flpBotoes.Controls.Add(btnNovo);
            flpBotoes.Controls.Add(btnSalvar);
            flpBotoes.Controls.Add(btnRemover);
            flpBotoes.Controls.Add(btnFechar);
            flpBotoes.Dock = DockStyle.Top;
            flpBotoes.Location = new Point(0, 95);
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
            dgvProdutos.Location = new Point(0, 137);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.Size = new Size(760, 343);
            dgvProdutos.TabIndex = 2;
            dgvProdutos.SelectionChanged += dgvProdutos_SelectionChanged;
            //
            // FrmProdutosPromocao
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnFechar;
            ClientSize = new Size(760, 480);
            Controls.Add(dgvProdutos);
            Controls.Add(flpBotoes);
            Controls.Add(grpItem);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(640, 400);
            Name = "FrmProdutosPromocao";
            ShowInTaskbar = false;
            Text = "Produtos da promoção";
            grpItem.ResumeLayout(false);
            tblCampos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudDesconto).EndInit();
            flpBotoes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpItem;
        private TableLayoutPanel tblCampos;
        private Label lblProduto;
        private ComboBox cboProduto;
        private Label lblPreco;
        private Label lblPrecoValor;
        private Label lblDesconto;
        private NumericUpDown nudDesconto;
        private Label lblPromocional;
        private Label lblPromocionalValor;
        private FlowLayoutPanel flpBotoes;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnRemover;
        private Button btnFechar;
        private DataGridView dgvProdutos;
    }
}
