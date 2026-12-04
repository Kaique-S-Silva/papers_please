namespace papers_please.src.Forms.Vendas
{
    partial class FrmConsultaVendas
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
            flpFiltro = new FlowLayoutPanel();
            lblDe = new Label();
            dtpInicio = new DateTimePicker();
            lblAte = new Label();
            dtpFim = new DateTimePicker();
            btnPesquisar = new Button();
            btnCancelarVenda = new Button();
            cardQuantidade = new Componentes.CardIndicador();
            cardTotal = new Componentes.CardIndicador();
            splDivisao = new SplitContainer();
            dgvVendas = new DataGridView();
            grpItens = new GroupBox();
            dgvItens = new DataGridView();
            flpFiltro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splDivisao).BeginInit();
            splDivisao.Panel1.SuspendLayout();
            splDivisao.Panel2.SuspendLayout();
            splDivisao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVendas).BeginInit();
            grpItens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItens).BeginInit();
            SuspendLayout();
            //
            // flpFiltro
            //
            flpFiltro.Controls.Add(lblDe);
            flpFiltro.Controls.Add(dtpInicio);
            flpFiltro.Controls.Add(lblAte);
            flpFiltro.Controls.Add(dtpFim);
            flpFiltro.Controls.Add(btnPesquisar);
            flpFiltro.Controls.Add(btnCancelarVenda);
            flpFiltro.Controls.Add(cardQuantidade);
            flpFiltro.Controls.Add(cardTotal);
            flpFiltro.Dock = DockStyle.Top;
            flpFiltro.Location = new Point(0, 0);
            flpFiltro.Name = "flpFiltro";
            flpFiltro.Padding = new Padding(5);
            flpFiltro.Size = new Size(940, 80);
            flpFiltro.TabIndex = 0;
            flpFiltro.WrapContents = false;
            //
            // lblDe
            //
            lblDe.AutoSize = true;
            lblDe.Margin = new Padding(3, 27, 3, 0);
            lblDe.Name = "lblDe";
            lblDe.TabIndex = 0;
            lblDe.Text = "De:";
            //
            // dtpInicio
            //
            dtpInicio.Format = DateTimePickerFormat.Short;
            dtpInicio.Margin = new Padding(3, 23, 3, 3);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(110, 23);
            dtpInicio.TabIndex = 0;
            //
            // lblAte
            //
            lblAte.AutoSize = true;
            lblAte.Margin = new Padding(10, 27, 3, 0);
            lblAte.Name = "lblAte";
            lblAte.TabIndex = 0;
            lblAte.Text = "Até:";
            //
            // dtpFim
            //
            dtpFim.Format = DateTimePickerFormat.Short;
            dtpFim.Margin = new Padding(3, 23, 3, 3);
            dtpFim.Name = "dtpFim";
            dtpFim.Size = new Size(110, 23);
            dtpFim.TabIndex = 1;
            //
            // btnPesquisar
            //
            btnPesquisar.Margin = new Padding(10, 21, 3, 3);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(90, 28);
            btnPesquisar.TabIndex = 2;
            btnPesquisar.Tag = "primario";
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            //
            // btnCancelarVenda
            //
            btnCancelarVenda.Margin = new Padding(3, 21, 20, 3);
            btnCancelarVenda.Name = "btnCancelarVenda";
            btnCancelarVenda.Size = new Size(90, 28);
            btnCancelarVenda.TabIndex = 3;
            btnCancelarVenda.Tag = "perigo";
            btnCancelarVenda.Text = "Cancelar";
            btnCancelarVenda.UseVisualStyleBackColor = true;
            btnCancelarVenda.Click += btnCancelarVenda_Click;
            //
            // cardQuantidade
            //
            cardQuantidade.Name = "cardQuantidade";
            cardQuantidade.TabIndex = 4;
            cardQuantidade.Titulo = "Vendas concluídas";
            //
            // cardTotal
            //
            cardTotal.Name = "cardTotal";
            cardTotal.TabIndex = 5;
            cardTotal.Titulo = "Total do período";
            cardTotal.Valor = "R$ 0,00";
            //
            // splDivisao
            //
            splDivisao.Dock = DockStyle.Fill;
            splDivisao.Location = new Point(0, 80);
            splDivisao.Name = "splDivisao";
            splDivisao.Orientation = Orientation.Horizontal;
            //
            // splDivisao.Panel1
            //
            splDivisao.Panel1.Controls.Add(dgvVendas);
            //
            // splDivisao.Panel2
            //
            splDivisao.Panel2.Controls.Add(grpItens);
            splDivisao.Size = new Size(940, 480);
            splDivisao.SplitterDistance = 290;
            splDivisao.TabIndex = 1;
            //
            // dgvVendas
            //
            dgvVendas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVendas.Dock = DockStyle.Fill;
            dgvVendas.Location = new Point(0, 0);
            dgvVendas.Name = "dgvVendas";
            dgvVendas.Size = new Size(940, 290);
            dgvVendas.TabIndex = 0;
            dgvVendas.SelectionChanged += dgvVendas_SelectionChanged;
            //
            // grpItens
            //
            grpItens.Controls.Add(dgvItens);
            grpItens.Dock = DockStyle.Fill;
            grpItens.Location = new Point(0, 0);
            grpItens.Name = "grpItens";
            grpItens.Size = new Size(940, 186);
            grpItens.TabIndex = 0;
            grpItens.TabStop = false;
            grpItens.Text = "Itens da venda selecionada";
            //
            // dgvItens
            //
            dgvItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItens.Dock = DockStyle.Fill;
            dgvItens.Location = new Point(3, 19);
            dgvItens.Name = "dgvItens";
            dgvItens.Size = new Size(934, 164);
            dgvItens.TabIndex = 0;
            //
            // FrmConsultaVendas
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 560);
            Controls.Add(splDivisao);
            Controls.Add(flpFiltro);
            MinimumSize = new Size(900, 480);
            Name = "FrmConsultaVendas";
            Text = "Consultar vendas";
            flpFiltro.ResumeLayout(false);
            flpFiltro.PerformLayout();
            splDivisao.Panel1.ResumeLayout(false);
            splDivisao.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splDivisao).EndInit();
            splDivisao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVendas).EndInit();
            grpItens.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItens).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpFiltro;
        private Label lblDe;
        private DateTimePicker dtpInicio;
        private Label lblAte;
        private DateTimePicker dtpFim;
        private Button btnPesquisar;
        private Button btnCancelarVenda;
        private Componentes.CardIndicador cardQuantidade;
        private Componentes.CardIndicador cardTotal;
        private SplitContainer splDivisao;
        private DataGridView dgvVendas;
        private GroupBox grpItens;
        private DataGridView dgvItens;
    }
}
