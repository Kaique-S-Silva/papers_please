namespace papers_please.src.Forms.Estoque
{
    partial class FrmEstoque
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
            grpMovimento = new GroupBox();
            tblMovimento = new TableLayoutPanel();
            lblProduto = new Label();
            cboProduto = new ComboBox();
            lblEstoque = new Label();
            lblEstoqueValor = new Label();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblMotivo = new Label();
            cboMotivo = new ComboBox();
            lblQuantidade = new Label();
            nudQuantidade = new NumericUpDown();
            lblObservacao = new Label();
            txtObservacao = new TextBox();
            btnRegistrar = new Button();
            flpFiltro = new FlowLayoutPanel();
            txtBusca = new TextBox();
            chkSomenteBaixo = new CheckBox();
            btnAtualizar = new Button();
            cardProdutos = new Componentes.CardIndicador();
            cardBaixo = new Componentes.CardIndicador();
            splDivisao = new SplitContainer();
            dgvEstoque = new DataGridView();
            grpHistorico = new GroupBox();
            dgvHistorico = new DataGridView();
            grpMovimento.SuspendLayout();
            tblMovimento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            flpFiltro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splDivisao).BeginInit();
            splDivisao.Panel1.SuspendLayout();
            splDivisao.Panel2.SuspendLayout();
            splDivisao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEstoque).BeginInit();
            grpHistorico.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorico).BeginInit();
            SuspendLayout();
            //
            // grpMovimento
            //
            grpMovimento.Controls.Add(tblMovimento);
            grpMovimento.Dock = DockStyle.Top;
            grpMovimento.Location = new Point(0, 0);
            grpMovimento.Name = "grpMovimento";
            grpMovimento.Size = new Size(980, 125);
            grpMovimento.TabIndex = 0;
            grpMovimento.TabStop = false;
            grpMovimento.Text = "Movimentação manual (ajuste, perda ou devolução)";
            //
            // tblMovimento
            //
            tblMovimento.ColumnCount = 6;
            tblMovimento.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tblMovimento.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblMovimento.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tblMovimento.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblMovimento.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tblMovimento.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblMovimento.Controls.Add(lblProduto, 0, 0);
            tblMovimento.Controls.Add(cboProduto, 1, 0);
            tblMovimento.Controls.Add(lblEstoque, 4, 0);
            tblMovimento.Controls.Add(lblEstoqueValor, 5, 0);
            tblMovimento.Controls.Add(lblTipo, 0, 1);
            tblMovimento.Controls.Add(cboTipo, 1, 1);
            tblMovimento.Controls.Add(lblMotivo, 2, 1);
            tblMovimento.Controls.Add(cboMotivo, 3, 1);
            tblMovimento.Controls.Add(lblQuantidade, 4, 1);
            tblMovimento.Controls.Add(nudQuantidade, 5, 1);
            tblMovimento.Controls.Add(lblObservacao, 0, 2);
            tblMovimento.Controls.Add(txtObservacao, 1, 2);
            tblMovimento.Controls.Add(btnRegistrar, 5, 2);
            tblMovimento.Dock = DockStyle.Fill;
            tblMovimento.Location = new Point(3, 19);
            tblMovimento.Name = "tblMovimento";
            tblMovimento.RowCount = 3;
            tblMovimento.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblMovimento.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblMovimento.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblMovimento.Size = new Size(974, 103);
            tblMovimento.TabIndex = 0;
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
            tblMovimento.SetColumnSpan(cboProduto, 3);
            cboProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduto.Name = "cboProduto";
            cboProduto.TabIndex = 0;
            cboProduto.SelectedIndexChanged += cboProduto_SelectedIndexChanged;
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
            lblEstoqueValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstoqueValor.Name = "lblEstoqueValor";
            lblEstoqueValor.TabIndex = 0;
            lblEstoqueValor.Text = "-";
            lblEstoqueValor.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTipo
            //
            lblTipo.Dock = DockStyle.Fill;
            lblTipo.Name = "lblTipo";
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo*:";
            lblTipo.TextAlign = ContentAlignment.MiddleRight;
            //
            // cboTipo
            //
            cboTipo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Name = "cboTipo";
            cboTipo.TabIndex = 1;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
            //
            // lblMotivo
            //
            lblMotivo.Dock = DockStyle.Fill;
            lblMotivo.Name = "lblMotivo";
            lblMotivo.TabIndex = 0;
            lblMotivo.Text = "Motivo*:";
            lblMotivo.TextAlign = ContentAlignment.MiddleRight;
            //
            // cboMotivo
            //
            cboMotivo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboMotivo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMotivo.Name = "cboMotivo";
            cboMotivo.TabIndex = 2;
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
            nudQuantidade.TabIndex = 3;
            nudQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblObservacao
            //
            lblObservacao.Dock = DockStyle.Fill;
            lblObservacao.Name = "lblObservacao";
            lblObservacao.TabIndex = 0;
            lblObservacao.Text = "Observação:";
            lblObservacao.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtObservacao
            //
            txtObservacao.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblMovimento.SetColumnSpan(txtObservacao, 3);
            txtObservacao.MaxLength = 200;
            txtObservacao.Name = "txtObservacao";
            txtObservacao.TabIndex = 4;
            //
            // btnRegistrar
            //
            btnRegistrar.Anchor = AnchorStyles.Left;
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(90, 28);
            btnRegistrar.TabIndex = 5;
            btnRegistrar.Tag = "primario";
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            //
            // flpFiltro
            //
            flpFiltro.Controls.Add(txtBusca);
            flpFiltro.Controls.Add(chkSomenteBaixo);
            flpFiltro.Controls.Add(btnAtualizar);
            flpFiltro.Controls.Add(cardProdutos);
            flpFiltro.Controls.Add(cardBaixo);
            flpFiltro.Dock = DockStyle.Top;
            flpFiltro.Location = new Point(0, 125);
            flpFiltro.Name = "flpFiltro";
            flpFiltro.Padding = new Padding(5);
            flpFiltro.Size = new Size(980, 75);
            flpFiltro.TabIndex = 1;
            flpFiltro.WrapContents = false;
            //
            // txtBusca
            //
            txtBusca.Margin = new Padding(3, 23, 3, 3);
            txtBusca.Name = "txtBusca";
            txtBusca.PlaceholderText = "Filtrar por produto, categoria ou local...";
            txtBusca.Size = new Size(260, 23);
            txtBusca.TabIndex = 0;
            txtBusca.TextChanged += txtBusca_TextChanged;
            //
            // chkSomenteBaixo
            //
            chkSomenteBaixo.AutoSize = true;
            chkSomenteBaixo.Margin = new Padding(10, 25, 3, 3);
            chkSomenteBaixo.Name = "chkSomenteBaixo";
            chkSomenteBaixo.TabIndex = 1;
            chkSomenteBaixo.Text = "Somente estoque baixo";
            chkSomenteBaixo.UseVisualStyleBackColor = true;
            chkSomenteBaixo.CheckedChanged += txtBusca_TextChanged;
            //
            // btnAtualizar
            //
            btnAtualizar.Margin = new Padding(10, 21, 20, 3);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(90, 28);
            btnAtualizar.TabIndex = 2;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            //
            // cardProdutos
            //
            cardProdutos.Name = "cardProdutos";
            cardProdutos.TabIndex = 3;
            cardProdutos.Titulo = "Produtos";
            //
            // cardBaixo
            //
            cardBaixo.Name = "cardBaixo";
            cardBaixo.TabIndex = 4;
            cardBaixo.Titulo = "Estoque baixo";
            //
            // splDivisao
            //
            splDivisao.Dock = DockStyle.Fill;
            splDivisao.Location = new Point(0, 200);
            splDivisao.Name = "splDivisao";
            splDivisao.Orientation = Orientation.Horizontal;
            //
            // splDivisao.Panel1
            //
            splDivisao.Panel1.Controls.Add(dgvEstoque);
            //
            // splDivisao.Panel2
            //
            splDivisao.Panel2.Controls.Add(grpHistorico);
            splDivisao.Size = new Size(980, 440);
            splDivisao.SplitterDistance = 240;
            splDivisao.TabIndex = 2;
            //
            // dgvEstoque
            //
            dgvEstoque.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstoque.Dock = DockStyle.Fill;
            dgvEstoque.Location = new Point(0, 0);
            dgvEstoque.Name = "dgvEstoque";
            dgvEstoque.Size = new Size(980, 240);
            dgvEstoque.TabIndex = 0;
            dgvEstoque.SelectionChanged += dgvEstoque_SelectionChanged;
            //
            // grpHistorico
            //
            grpHistorico.Controls.Add(dgvHistorico);
            grpHistorico.Dock = DockStyle.Fill;
            grpHistorico.Location = new Point(0, 0);
            grpHistorico.Name = "grpHistorico";
            grpHistorico.Size = new Size(980, 196);
            grpHistorico.TabIndex = 0;
            grpHistorico.TabStop = false;
            grpHistorico.Text = "Movimentações do produto selecionado";
            //
            // dgvHistorico
            //
            dgvHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorico.Dock = DockStyle.Fill;
            dgvHistorico.Location = new Point(3, 19);
            dgvHistorico.Name = "dgvHistorico";
            dgvHistorico.Size = new Size(974, 174);
            dgvHistorico.TabIndex = 0;
            //
            // FrmEstoque
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 640);
            Controls.Add(splDivisao);
            Controls.Add(flpFiltro);
            Controls.Add(grpMovimento);
            MinimumSize = new Size(900, 560);
            Name = "FrmEstoque";
            Text = "Estoque";
            grpMovimento.ResumeLayout(false);
            tblMovimento.ResumeLayout(false);
            tblMovimento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            flpFiltro.ResumeLayout(false);
            flpFiltro.PerformLayout();
            splDivisao.Panel1.ResumeLayout(false);
            splDivisao.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splDivisao).EndInit();
            splDivisao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEstoque).EndInit();
            grpHistorico.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistorico).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpMovimento;
        private TableLayoutPanel tblMovimento;
        private Label lblProduto;
        private ComboBox cboProduto;
        private Label lblEstoque;
        private Label lblEstoqueValor;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblMotivo;
        private ComboBox cboMotivo;
        private Label lblQuantidade;
        private NumericUpDown nudQuantidade;
        private Label lblObservacao;
        private TextBox txtObservacao;
        private Button btnRegistrar;
        private FlowLayoutPanel flpFiltro;
        private TextBox txtBusca;
        private CheckBox chkSomenteBaixo;
        private Button btnAtualizar;
        private Componentes.CardIndicador cardProdutos;
        private Componentes.CardIndicador cardBaixo;
        private SplitContainer splDivisao;
        private DataGridView dgvEstoque;
        private GroupBox grpHistorico;
        private DataGridView dgvHistorico;
    }
}
