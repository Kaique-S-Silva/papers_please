namespace papers_please.src.Forms.Compras
{
    partial class FrmPedidoCompra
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
            grpPedido = new GroupBox();
            tblPedido = new TableLayoutPanel();
            lblFornecedor = new Label();
            cboFornecedor = new ComboBox();
            chkTodosProdutos = new CheckBox();
            grpItem = new GroupBox();
            tblItem = new TableLayoutPanel();
            lblProduto = new Label();
            cboProduto = new ComboBox();
            lblQuantidade = new Label();
            nudQuantidade = new NumericUpDown();
            lblCusto = new Label();
            nudCusto = new NumericUpDown();
            lblEstoque = new Label();
            lblEstoqueValor = new Label();
            btnAdicionar = new Button();
            dgvItens = new DataGridView();
            flpRodape = new FlowLayoutPanel();
            btnRemoverItem = new Button();
            grpObservacao = new GroupBox();
            txtObservacao = new TextBox();
            cardTotal = new Componentes.CardIndicador();
            btnGravar = new Button();
            btnLimpar = new Button();
            grpPedido.SuspendLayout();
            tblPedido.SuspendLayout();
            grpItem.SuspendLayout();
            tblItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCusto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItens).BeginInit();
            flpRodape.SuspendLayout();
            grpObservacao.SuspendLayout();
            SuspendLayout();
            //
            // grpPedido
            //
            grpPedido.Controls.Add(tblPedido);
            grpPedido.Dock = DockStyle.Top;
            grpPedido.Location = new Point(0, 0);
            grpPedido.Name = "grpPedido";
            grpPedido.Size = new Size(900, 60);
            grpPedido.TabIndex = 0;
            grpPedido.TabStop = false;
            grpPedido.Text = "Pedido";
            //
            // tblPedido
            //
            tblPedido.ColumnCount = 3;
            tblPedido.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tblPedido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPedido.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260F));
            tblPedido.Controls.Add(lblFornecedor, 0, 0);
            tblPedido.Controls.Add(cboFornecedor, 1, 0);
            tblPedido.Controls.Add(chkTodosProdutos, 2, 0);
            tblPedido.Dock = DockStyle.Fill;
            tblPedido.Location = new Point(3, 19);
            tblPedido.Name = "tblPedido";
            tblPedido.RowCount = 1;
            tblPedido.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblPedido.Size = new Size(894, 38);
            tblPedido.TabIndex = 0;
            //
            // lblFornecedor
            //
            lblFornecedor.Dock = DockStyle.Fill;
            lblFornecedor.Name = "lblFornecedor";
            lblFornecedor.TabIndex = 0;
            lblFornecedor.Text = "Fornecedor*:";
            lblFornecedor.TextAlign = ContentAlignment.MiddleRight;
            //
            // cboFornecedor
            //
            cboFornecedor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboFornecedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFornecedor.Name = "cboFornecedor";
            cboFornecedor.TabIndex = 0;
            cboFornecedor.SelectedIndexChanged += cboFornecedor_SelectedIndexChanged;
            //
            // chkTodosProdutos
            //
            chkTodosProdutos.Anchor = AnchorStyles.Left;
            chkTodosProdutos.AutoSize = true;
            chkTodosProdutos.Margin = new Padding(10, 3, 3, 3);
            chkTodosProdutos.Name = "chkTodosProdutos";
            chkTodosProdutos.TabIndex = 1;
            chkTodosProdutos.Text = "Mostrar todos os produtos";
            chkTodosProdutos.UseVisualStyleBackColor = true;
            chkTodosProdutos.CheckedChanged += chkTodosProdutos_CheckedChanged;
            //
            // grpItem
            //
            grpItem.Controls.Add(tblItem);
            grpItem.Dock = DockStyle.Top;
            grpItem.Location = new Point(0, 60);
            grpItem.Name = "grpItem";
            grpItem.Size = new Size(900, 90);
            grpItem.TabIndex = 1;
            grpItem.TabStop = false;
            grpItem.Text = "Adicionar item";
            //
            // tblItem
            //
            tblItem.ColumnCount = 6;
            tblItem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tblItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblItem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tblItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblItem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tblItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblItem.Controls.Add(lblProduto, 0, 0);
            tblItem.Controls.Add(cboProduto, 1, 0);
            tblItem.Controls.Add(lblQuantidade, 4, 0);
            tblItem.Controls.Add(nudQuantidade, 5, 0);
            tblItem.Controls.Add(lblCusto, 0, 1);
            tblItem.Controls.Add(nudCusto, 1, 1);
            tblItem.Controls.Add(lblEstoque, 2, 1);
            tblItem.Controls.Add(lblEstoqueValor, 3, 1);
            tblItem.Controls.Add(btnAdicionar, 5, 1);
            tblItem.Dock = DockStyle.Fill;
            tblItem.Location = new Point(3, 19);
            tblItem.Name = "tblItem";
            tblItem.RowCount = 2;
            tblItem.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblItem.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblItem.Size = new Size(894, 68);
            tblItem.TabIndex = 0;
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
            tblItem.SetColumnSpan(cboProduto, 3);
            cboProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduto.Name = "cboProduto";
            cboProduto.TabIndex = 0;
            cboProduto.SelectedIndexChanged += cboProduto_SelectedIndexChanged;
            //
            // lblQuantidade
            //
            lblQuantidade.Dock = DockStyle.Fill;
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.TabIndex = 0;
            lblQuantidade.Text = "Qtd*:";
            lblQuantidade.TextAlign = ContentAlignment.MiddleRight;
            //
            // nudQuantidade
            //
            nudQuantidade.Anchor = AnchorStyles.Left;
            nudQuantidade.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(80, 23);
            nudQuantidade.TabIndex = 1;
            nudQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblCusto
            //
            lblCusto.Dock = DockStyle.Fill;
            lblCusto.Name = "lblCusto";
            lblCusto.TabIndex = 0;
            lblCusto.Text = "Custo unit.*:";
            lblCusto.TextAlign = ContentAlignment.MiddleRight;
            //
            // nudCusto
            //
            nudCusto.Anchor = AnchorStyles.Left;
            nudCusto.DecimalPlaces = 2;
            nudCusto.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudCusto.Name = "nudCusto";
            nudCusto.Size = new Size(120, 23);
            nudCusto.TabIndex = 2;
            nudCusto.ThousandsSeparator = true;
            //
            // lblEstoque
            //
            lblEstoque.Dock = DockStyle.Fill;
            lblEstoque.Name = "lblEstoque";
            lblEstoque.TabIndex = 0;
            lblEstoque.Text = "Em estoque:";
            lblEstoque.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblEstoqueValor
            //
            lblEstoqueValor.Dock = DockStyle.Fill;
            lblEstoqueValor.Name = "lblEstoqueValor";
            lblEstoqueValor.TabIndex = 0;
            lblEstoqueValor.Text = "-";
            lblEstoqueValor.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnAdicionar
            //
            btnAdicionar.Anchor = AnchorStyles.Left;
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(90, 28);
            btnAdicionar.TabIndex = 3;
            btnAdicionar.Tag = "primario";
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            //
            // dgvItens
            //
            dgvItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItens.Dock = DockStyle.Fill;
            dgvItens.Location = new Point(0, 150);
            dgvItens.Name = "dgvItens";
            dgvItens.Size = new Size(900, 370);
            dgvItens.TabIndex = 2;
            //
            // flpRodape
            //
            flpRodape.Controls.Add(btnRemoverItem);
            flpRodape.Controls.Add(grpObservacao);
            flpRodape.Controls.Add(cardTotal);
            flpRodape.Controls.Add(btnGravar);
            flpRodape.Controls.Add(btnLimpar);
            flpRodape.Dock = DockStyle.Bottom;
            flpRodape.Location = new Point(0, 520);
            flpRodape.Name = "flpRodape";
            flpRodape.Padding = new Padding(5);
            flpRodape.Size = new Size(900, 80);
            flpRodape.TabIndex = 3;
            flpRodape.WrapContents = false;
            //
            // btnRemoverItem
            //
            btnRemoverItem.Margin = new Padding(3, 22, 20, 3);
            btnRemoverItem.Name = "btnRemoverItem";
            btnRemoverItem.Size = new Size(90, 28);
            btnRemoverItem.TabIndex = 0;
            btnRemoverItem.Tag = "perigo";
            btnRemoverItem.Text = "Remover item";
            btnRemoverItem.UseVisualStyleBackColor = true;
            btnRemoverItem.Click += btnRemoverItem_Click;
            //
            // grpObservacao
            //
            grpObservacao.Controls.Add(txtObservacao);
            grpObservacao.Margin = new Padding(3, 5, 10, 3);
            grpObservacao.Name = "grpObservacao";
            grpObservacao.Size = new Size(300, 60);
            grpObservacao.TabIndex = 1;
            grpObservacao.TabStop = false;
            grpObservacao.Text = "Observação";
            //
            // txtObservacao
            //
            txtObservacao.Location = new Point(10, 24);
            txtObservacao.MaxLength = 200;
            txtObservacao.Name = "txtObservacao";
            txtObservacao.Size = new Size(280, 23);
            txtObservacao.TabIndex = 0;
            //
            // cardTotal
            //
            cardTotal.Name = "cardTotal";
            cardTotal.TabIndex = 2;
            cardTotal.Titulo = "Total do pedido";
            cardTotal.Valor = "R$ 0,00";
            //
            // btnGravar
            //
            btnGravar.Margin = new Padding(20, 22, 3, 3);
            btnGravar.Name = "btnGravar";
            btnGravar.Size = new Size(90, 28);
            btnGravar.TabIndex = 3;
            btnGravar.Tag = "primario";
            btnGravar.Text = "Gravar pedido";
            btnGravar.UseVisualStyleBackColor = true;
            btnGravar.Click += btnGravar_Click;
            //
            // btnLimpar
            //
            btnLimpar.Margin = new Padding(3, 22, 3, 3);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(90, 28);
            btnLimpar.TabIndex = 4;
            btnLimpar.Text = "Novo pedido";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            //
            // FrmPedidoCompra
            //
            AcceptButton = btnAdicionar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(dgvItens);
            Controls.Add(flpRodape);
            Controls.Add(grpItem);
            Controls.Add(grpPedido);
            MinimumSize = new Size(880, 520);
            Name = "FrmPedidoCompra";
            Text = "Novo pedido de compra";
            grpPedido.ResumeLayout(false);
            tblPedido.ResumeLayout(false);
            tblPedido.PerformLayout();
            grpItem.ResumeLayout(false);
            tblItem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCusto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItens).EndInit();
            flpRodape.ResumeLayout(false);
            grpObservacao.ResumeLayout(false);
            grpObservacao.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpPedido;
        private TableLayoutPanel tblPedido;
        private Label lblFornecedor;
        private ComboBox cboFornecedor;
        private CheckBox chkTodosProdutos;
        private GroupBox grpItem;
        private TableLayoutPanel tblItem;
        private Label lblProduto;
        private ComboBox cboProduto;
        private Label lblQuantidade;
        private NumericUpDown nudQuantidade;
        private Label lblCusto;
        private NumericUpDown nudCusto;
        private Label lblEstoque;
        private Label lblEstoqueValor;
        private Button btnAdicionar;
        private DataGridView dgvItens;
        private FlowLayoutPanel flpRodape;
        private Button btnRemoverItem;
        private GroupBox grpObservacao;
        private TextBox txtObservacao;
        private Componentes.CardIndicador cardTotal;
        private Button btnGravar;
        private Button btnLimpar;
    }
}
