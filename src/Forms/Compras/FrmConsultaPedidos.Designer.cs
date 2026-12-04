namespace papers_please.src.Forms.Compras
{
    partial class FrmConsultaPedidos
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
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnPesquisar = new Button();
            btnReceber = new Button();
            btnCancelarPedido = new Button();
            cardQuantidade = new Componentes.CardIndicador();
            cardTotal = new Componentes.CardIndicador();
            splDivisao = new SplitContainer();
            dgvPedidos = new DataGridView();
            grpItens = new GroupBox();
            dgvItens = new DataGridView();
            flpFiltro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splDivisao).BeginInit();
            splDivisao.Panel1.SuspendLayout();
            splDivisao.Panel2.SuspendLayout();
            splDivisao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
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
            flpFiltro.Controls.Add(lblStatus);
            flpFiltro.Controls.Add(cboStatus);
            flpFiltro.Controls.Add(btnPesquisar);
            flpFiltro.Controls.Add(btnReceber);
            flpFiltro.Controls.Add(btnCancelarPedido);
            flpFiltro.Controls.Add(cardQuantidade);
            flpFiltro.Controls.Add(cardTotal);
            flpFiltro.Dock = DockStyle.Top;
            flpFiltro.Location = new Point(0, 0);
            flpFiltro.Name = "flpFiltro";
            flpFiltro.Padding = new Padding(5);
            flpFiltro.Size = new Size(1220, 80);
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
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Margin = new Padding(10, 27, 3, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Status:";
            //
            // cboStatus
            //
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Margin = new Padding(3, 23, 3, 3);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(110, 23);
            cboStatus.TabIndex = 2;
            //
            // btnReceber
            //
            btnReceber.Margin = new Padding(20, 21, 3, 3);
            btnReceber.Name = "btnReceber";
            btnReceber.Size = new Size(90, 28);
            btnReceber.TabIndex = 4;
            btnReceber.Tag = "primario";
            btnReceber.Text = "Receber";
            btnReceber.UseVisualStyleBackColor = true;
            btnReceber.Click += btnReceber_Click;
            //
            // btnPesquisar
            //
            btnPesquisar.Margin = new Padding(10, 21, 3, 3);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(90, 28);
            btnPesquisar.TabIndex = 3;
            btnPesquisar.Tag = "primario";
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            //
            // btnCancelarPedido
            //
            btnCancelarPedido.Margin = new Padding(3, 21, 20, 3);
            btnCancelarPedido.Name = "btnCancelarPedido";
            btnCancelarPedido.Size = new Size(90, 28);
            btnCancelarPedido.TabIndex = 5;
            btnCancelarPedido.Tag = "perigo";
            btnCancelarPedido.Text = "Cancelar";
            btnCancelarPedido.UseVisualStyleBackColor = true;
            btnCancelarPedido.Click += btnCancelarPedido_Click;
            //
            // cardQuantidade
            //
            cardQuantidade.Name = "cardQuantidade";
            cardQuantidade.TabIndex = 6;
            cardQuantidade.Titulo = "Pedidos em aberto";
            //
            // cardTotal
            //
            cardTotal.Name = "cardTotal";
            cardTotal.TabIndex = 7;
            cardTotal.Titulo = "Total recebido";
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
            splDivisao.Panel1.Controls.Add(dgvPedidos);
            //
            // splDivisao.Panel2
            //
            splDivisao.Panel2.Controls.Add(grpItens);
            splDivisao.Size = new Size(1220, 480);
            splDivisao.SplitterDistance = 290;
            splDivisao.TabIndex = 1;
            //
            // dgvPedidos
            //
            dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidos.Dock = DockStyle.Fill;
            dgvPedidos.Location = new Point(0, 0);
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.Size = new Size(1220, 290);
            dgvPedidos.TabIndex = 0;
            dgvPedidos.SelectionChanged += dgvPedidos_SelectionChanged;
            //
            // grpItens
            //
            grpItens.Controls.Add(dgvItens);
            grpItens.Dock = DockStyle.Fill;
            grpItens.Location = new Point(0, 0);
            grpItens.Name = "grpItens";
            grpItens.Size = new Size(1220, 186);
            grpItens.TabIndex = 0;
            grpItens.TabStop = false;
            grpItens.Text = "Itens do pedido selecionado";
            //
            // dgvItens
            //
            dgvItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItens.Dock = DockStyle.Fill;
            dgvItens.Location = new Point(3, 19);
            dgvItens.Name = "dgvItens";
            dgvItens.Size = new Size(1214, 164);
            dgvItens.TabIndex = 0;
            //
            // FrmConsultaPedidos
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 560);
            Controls.Add(splDivisao);
            Controls.Add(flpFiltro);
            MinimumSize = new Size(1200, 480);
            Name = "FrmConsultaPedidos";
            Text = "Consultar pedidos de compra";
            flpFiltro.ResumeLayout(false);
            flpFiltro.PerformLayout();
            splDivisao.Panel1.ResumeLayout(false);
            splDivisao.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splDivisao).EndInit();
            splDivisao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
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
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnPesquisar;
        private Button btnReceber;
        private Button btnCancelarPedido;
        private Componentes.CardIndicador cardQuantidade;
        private Componentes.CardIndicador cardTotal;
        private SplitContainer splDivisao;
        private DataGridView dgvPedidos;
        private GroupBox grpItens;
        private DataGridView dgvItens;
    }
}
