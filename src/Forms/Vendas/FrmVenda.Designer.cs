namespace papers_please.src.Forms.Vendas
{
    partial class FrmVenda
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
            grpVenda = new GroupBox();
            tblVenda = new TableLayoutPanel();
            lblCliente = new Label();
            cboCliente = new ComboBox();
            lblPagamento = new Label();
            cboPagamento = new ComboBox();
            grpItem = new GroupBox();
            tblItem = new TableLayoutPanel();
            lblProduto = new Label();
            cboProduto = new ComboBox();
            lblQuantidade = new Label();
            nudQuantidade = new NumericUpDown();
            lblPreco = new Label();
            lblPrecoValor = new Label();
            lblDisponivel = new Label();
            lblDisponivelValor = new Label();
            btnAdicionar = new Button();
            dgvItens = new DataGridView();
            flpRodape = new FlowLayoutPanel();
            btnRemoverItem = new Button();
            cardSubtotal = new Componentes.CardIndicador();
            grpDesconto = new GroupBox();
            nudDesconto = new NumericUpDown();
            cardTotal = new Componentes.CardIndicador();
            btnFinalizar = new Button();
            btnLimpar = new Button();
            grpVenda.SuspendLayout();
            tblVenda.SuspendLayout();
            grpItem.SuspendLayout();
            tblItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItens).BeginInit();
            flpRodape.SuspendLayout();
            grpDesconto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDesconto).BeginInit();
            SuspendLayout();
            //
            // grpVenda
            //
            grpVenda.Controls.Add(tblVenda);
            grpVenda.Dock = DockStyle.Top;
            grpVenda.Location = new Point(0, 0);
            grpVenda.Name = "grpVenda";
            grpVenda.Size = new Size(900, 60);
            grpVenda.TabIndex = 0;
            grpVenda.TabStop = false;
            grpVenda.Text = "Venda";
            //
            // tblVenda
            //
            tblVenda.ColumnCount = 4;
            tblVenda.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tblVenda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblVenda.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tblVenda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblVenda.Controls.Add(lblCliente, 0, 0);
            tblVenda.Controls.Add(cboCliente, 1, 0);
            tblVenda.Controls.Add(lblPagamento, 2, 0);
            tblVenda.Controls.Add(cboPagamento, 3, 0);
            tblVenda.Dock = DockStyle.Fill;
            tblVenda.Location = new Point(3, 19);
            tblVenda.Name = "tblVenda";
            tblVenda.RowCount = 1;
            tblVenda.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblVenda.Size = new Size(894, 38);
            tblVenda.TabIndex = 0;
            //
            // lblCliente
            //
            lblCliente.Dock = DockStyle.Fill;
            lblCliente.Name = "lblCliente";
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            lblCliente.TextAlign = ContentAlignment.MiddleRight;
            //
            // cboCliente
            //
            cboCliente.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Name = "cboCliente";
            cboCliente.TabIndex = 0;
            //
            // lblPagamento
            //
            lblPagamento.Dock = DockStyle.Fill;
            lblPagamento.Name = "lblPagamento";
            lblPagamento.TabIndex = 0;
            lblPagamento.Text = "Pagamento*:";
            lblPagamento.TextAlign = ContentAlignment.MiddleRight;
            //
            // cboPagamento
            //
            cboPagamento.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPagamento.Name = "cboPagamento";
            cboPagamento.TabIndex = 1;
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
            tblItem.Controls.Add(lblPreco, 0, 1);
            tblItem.Controls.Add(lblPrecoValor, 1, 1);
            tblItem.Controls.Add(lblDisponivel, 2, 1);
            tblItem.Controls.Add(lblDisponivelValor, 3, 1);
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
            // lblPreco
            //
            lblPreco.Dock = DockStyle.Fill;
            lblPreco.Name = "lblPreco";
            lblPreco.TabIndex = 0;
            lblPreco.Text = "Preço:";
            lblPreco.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblPrecoValor
            //
            lblPrecoValor.Dock = DockStyle.Fill;
            lblPrecoValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecoValor.Name = "lblPrecoValor";
            lblPrecoValor.TabIndex = 0;
            lblPrecoValor.Text = "-";
            lblPrecoValor.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblDisponivel
            //
            lblDisponivel.Dock = DockStyle.Fill;
            lblDisponivel.Name = "lblDisponivel";
            lblDisponivel.TabIndex = 0;
            lblDisponivel.Text = "Em estoque:";
            lblDisponivel.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblDisponivelValor
            //
            lblDisponivelValor.Dock = DockStyle.Fill;
            lblDisponivelValor.Name = "lblDisponivelValor";
            lblDisponivelValor.TabIndex = 0;
            lblDisponivelValor.Text = "-";
            lblDisponivelValor.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnAdicionar
            //
            btnAdicionar.Anchor = AnchorStyles.Left;
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(90, 28);
            btnAdicionar.TabIndex = 2;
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
            flpRodape.Controls.Add(cardSubtotal);
            flpRodape.Controls.Add(grpDesconto);
            flpRodape.Controls.Add(cardTotal);
            flpRodape.Controls.Add(btnFinalizar);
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
            // cardSubtotal
            //
            cardSubtotal.Name = "cardSubtotal";
            cardSubtotal.TabIndex = 1;
            cardSubtotal.Titulo = "Subtotal";
            cardSubtotal.Valor = "R$ 0,00";
            //
            // grpDesconto
            //
            grpDesconto.Controls.Add(nudDesconto);
            grpDesconto.Margin = new Padding(10, 5, 10, 3);
            grpDesconto.Name = "grpDesconto";
            grpDesconto.Size = new Size(140, 60);
            grpDesconto.TabIndex = 2;
            grpDesconto.TabStop = false;
            grpDesconto.Text = "Desconto (R$)";
            //
            // nudDesconto
            //
            nudDesconto.DecimalPlaces = 2;
            nudDesconto.Location = new Point(10, 24);
            nudDesconto.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudDesconto.Name = "nudDesconto";
            nudDesconto.Size = new Size(120, 23);
            nudDesconto.TabIndex = 0;
            nudDesconto.ThousandsSeparator = true;
            nudDesconto.ValueChanged += nudDesconto_ValueChanged;
            //
            // cardTotal
            //
            cardTotal.Name = "cardTotal";
            cardTotal.TabIndex = 3;
            cardTotal.Titulo = "Total";
            cardTotal.Valor = "R$ 0,00";
            //
            // btnFinalizar
            //
            btnFinalizar.Margin = new Padding(20, 22, 3, 3);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(90, 28);
            btnFinalizar.TabIndex = 4;
            btnFinalizar.Tag = "primario";
            btnFinalizar.Text = "Finalizar";
            btnFinalizar.UseVisualStyleBackColor = true;
            btnFinalizar.Click += btnFinalizar_Click;
            //
            // btnLimpar
            //
            btnLimpar.Margin = new Padding(3, 22, 3, 3);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(90, 28);
            btnLimpar.TabIndex = 5;
            btnLimpar.Text = "Nova venda";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            //
            // FrmVenda
            //
            AcceptButton = btnAdicionar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(dgvItens);
            Controls.Add(flpRodape);
            Controls.Add(grpItem);
            Controls.Add(grpVenda);
            MinimumSize = new Size(880, 520);
            Name = "FrmVenda";
            Text = "Nova venda";
            grpVenda.ResumeLayout(false);
            tblVenda.ResumeLayout(false);
            grpItem.ResumeLayout(false);
            tblItem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItens).EndInit();
            flpRodape.ResumeLayout(false);
            grpDesconto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudDesconto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpVenda;
        private TableLayoutPanel tblVenda;
        private Label lblCliente;
        private ComboBox cboCliente;
        private Label lblPagamento;
        private ComboBox cboPagamento;
        private GroupBox grpItem;
        private TableLayoutPanel tblItem;
        private Label lblProduto;
        private ComboBox cboProduto;
        private Label lblQuantidade;
        private NumericUpDown nudQuantidade;
        private Label lblPreco;
        private Label lblPrecoValor;
        private Label lblDisponivel;
        private Label lblDisponivelValor;
        private Button btnAdicionar;
        private DataGridView dgvItens;
        private FlowLayoutPanel flpRodape;
        private Button btnRemoverItem;
        private Componentes.CardIndicador cardSubtotal;
        private GroupBox grpDesconto;
        private NumericUpDown nudDesconto;
        private Componentes.CardIndicador cardTotal;
        private Button btnFinalizar;
        private Button btnLimpar;
    }
}
