namespace papers_please.src.Forms
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mnuPrincipal = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            categoriasToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            fornecedoresToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            usuáriosToolStripMenuItem = new ToolStripMenuItem();
            vendasToolStripMenuItem = new ToolStripMenuItem();
            comprasToolStripMenuItem = new ToolStripMenuItem();
            estoqueToolStripMenuItem = new ToolStripMenuItem();
            relatoriosToolStripMenuItem = new ToolStripMenuItem();
            sistemaToolStripMenuItem = new ToolStripMenuItem();
            statusBar = new StatusStrip();
            lblUsuario = new ToolStripStatusLabel();
            lblData = new ToolStripStatusLabel();
            tblIndicadores = new TableLayoutPanel();
            cardVendasHoje = new Componentes.CardIndicador();
            cardFatHoje = new Componentes.CardIndicador();
            cardFatMes = new Componentes.CardIndicador();
            cardEstoqueBaixo = new Componentes.CardIndicador();
            cardPedidos = new Componentes.CardIndicador();
            dgvEstoqueBaixo = new DataGridView();
            lbldgvEstoqueBaixo = new Label();
            mnuPrincipal.SuspendLayout();
            statusBar.SuspendLayout();
            tblIndicadores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEstoqueBaixo).BeginInit();
            SuspendLayout();
            //
            // mnuPrincipal
            //
            mnuPrincipal.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, vendasToolStripMenuItem, comprasToolStripMenuItem, estoqueToolStripMenuItem, relatoriosToolStripMenuItem, sistemaToolStripMenuItem });
            mnuPrincipal.Location = new Point(0, 0);
            mnuPrincipal.Name = "mnuPrincipal";
            mnuPrincipal.Padding = new Padding(6, 4, 0, 4);
            mnuPrincipal.Size = new Size(984, 27);
            mnuPrincipal.TabIndex = 0;
            //
            // cadastrosToolStripMenuItem
            //
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { categoriasToolStripMenuItem, produtosToolStripMenuItem, clientesToolStripMenuItem, fornecedoresToolStripMenuItem, toolStripSeparator1, usuáriosToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 19);
            cadastrosToolStripMenuItem.Text = "&Cadastros";
            //
            // categoriasToolStripMenuItem
            //
            categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            categoriasToolStripMenuItem.Size = new Size(145, 22);
            categoriasToolStripMenuItem.Text = "Categorias";
            categoriasToolStripMenuItem.Click += categoriasToolStripMenuItem_Click;
            //
            // produtosToolStripMenuItem
            //
            produtosToolStripMenuItem.Name = "produtosToolStripMenuItem";
            produtosToolStripMenuItem.Size = new Size(145, 22);
            produtosToolStripMenuItem.Text = "Produtos";
            produtosToolStripMenuItem.Click += produtosToolStripMenuItem_Click;
            //
            // clientesToolStripMenuItem
            //
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(145, 22);
            clientesToolStripMenuItem.Text = "Clientes";
            clientesToolStripMenuItem.Click += clientesToolStripMenuItem_Click;
            //
            // fornecedoresToolStripMenuItem
            //
            fornecedoresToolStripMenuItem.Name = "fornecedoresToolStripMenuItem";
            fornecedoresToolStripMenuItem.Size = new Size(145, 22);
            fornecedoresToolStripMenuItem.Text = "Fornecedores";
            fornecedoresToolStripMenuItem.Click += fornecedoresToolStripMenuItem_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(142, 6);
            //
            // usuáriosToolStripMenuItem
            //
            usuáriosToolStripMenuItem.Name = "usuáriosToolStripMenuItem";
            usuáriosToolStripMenuItem.Size = new Size(145, 22);
            usuáriosToolStripMenuItem.Text = "Usuários";
            usuáriosToolStripMenuItem.Click += usuariosToolStripMenuItem_Click;
            //
            // vendasToolStripMenuItem
            //
            vendasToolStripMenuItem.Name = "vendasToolStripMenuItem";
            vendasToolStripMenuItem.Size = new Size(56, 19);
            vendasToolStripMenuItem.Text = "&Vendas";
            //
            // comprasToolStripMenuItem
            //
            comprasToolStripMenuItem.Name = "comprasToolStripMenuItem";
            comprasToolStripMenuItem.Size = new Size(67, 19);
            comprasToolStripMenuItem.Text = "C&ompras";
            //
            // estoqueToolStripMenuItem
            //
            estoqueToolStripMenuItem.Name = "estoqueToolStripMenuItem";
            estoqueToolStripMenuItem.Size = new Size(61, 19);
            estoqueToolStripMenuItem.Text = "&Estoque";
            //
            // relatoriosToolStripMenuItem
            //
            relatoriosToolStripMenuItem.Name = "relatoriosToolStripMenuItem";
            relatoriosToolStripMenuItem.Size = new Size(71, 19);
            relatoriosToolStripMenuItem.Text = "&Relatórios";
            //
            // sistemaToolStripMenuItem
            //
            sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            sistemaToolStripMenuItem.Size = new Size(60, 19);
            sistemaToolStripMenuItem.Text = "&Sistema";
            //
            // statusBar
            //
            statusBar.Items.AddRange(new ToolStripItem[] { lblUsuario, lblData });
            statusBar.Location = new Point(0, 539);
            statusBar.Name = "statusBar";
            statusBar.Size = new Size(984, 22);
            statusBar.TabIndex = 1;
            statusBar.Text = "statusStrip1";
            //
            // lblUsuario
            //
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(969, 17);
            lblUsuario.Spring = true;
            lblUsuario.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblData
            //
            lblData.Name = "lblData";
            lblData.Size = new Size(0, 17);
            //
            // cardVendasHoje
            //
            cardVendasHoje.Dock = DockStyle.Fill;
            cardVendasHoje.Name = "cardVendasHoje";
            cardVendasHoje.TabIndex = 0;
            cardVendasHoje.Titulo = "Vendas hoje";
            //
            // cardFatHoje
            //
            cardFatHoje.Dock = DockStyle.Fill;
            cardFatHoje.Name = "cardFatHoje";
            cardFatHoje.TabIndex = 1;
            cardFatHoje.Titulo = "Fat. hoje";
            //
            // cardFatMes
            //
            cardFatMes.Dock = DockStyle.Fill;
            cardFatMes.Name = "cardFatMes";
            cardFatMes.TabIndex = 2;
            cardFatMes.Titulo = "Fat. do mês";
            //
            // cardEstoqueBaixo
            //
            cardEstoqueBaixo.Dock = DockStyle.Fill;
            cardEstoqueBaixo.Name = "cardEstoqueBaixo";
            cardEstoqueBaixo.TabIndex = 3;
            cardEstoqueBaixo.Titulo = "Estoque baixo";
            //
            // cardPedidos
            //
            cardPedidos.Dock = DockStyle.Fill;
            cardPedidos.Name = "cardPedidos";
            cardPedidos.TabIndex = 4;
            cardPedidos.Titulo = "Pedidos";
            //
            // tblIndicadores
            //
            tblIndicadores.ColumnCount = 5;
            tblIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblIndicadores.Controls.Add(cardVendasHoje, 0, 0);
            tblIndicadores.Controls.Add(cardFatHoje, 1, 0);
            tblIndicadores.Controls.Add(cardFatMes, 2, 0);
            tblIndicadores.Controls.Add(cardEstoqueBaixo, 3, 0);
            tblIndicadores.Controls.Add(cardPedidos, 4, 0);
            tblIndicadores.Dock = DockStyle.Top;
            tblIndicadores.Location = new Point(0, 27);
            tblIndicadores.Name = "tblIndicadores";
            tblIndicadores.Padding = new Padding(10);
            tblIndicadores.RowCount = 1;
            tblIndicadores.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblIndicadores.Size = new Size(984, 100);
            tblIndicadores.TabIndex = 2;
            //
            // dgvEstoqueBaixo
            //
            dgvEstoqueBaixo.AllowUserToAddRows = false;
            dgvEstoqueBaixo.AllowUserToDeleteRows = false;
            dgvEstoqueBaixo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEstoqueBaixo.BackgroundColor = Color.White;
            dgvEstoqueBaixo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstoqueBaixo.Dock = DockStyle.Fill;
            dgvEstoqueBaixo.Location = new Point(0, 142);
            dgvEstoqueBaixo.Name = "dgvEstoqueBaixo";
            dgvEstoqueBaixo.ReadOnly = true;
            dgvEstoqueBaixo.RowHeadersVisible = false;
            dgvEstoqueBaixo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstoqueBaixo.Size = new Size(984, 397);
            dgvEstoqueBaixo.TabIndex = 3;
            //
            // lbldgvEstoqueBaixo
            //
            lbldgvEstoqueBaixo.Dock = DockStyle.Top;
            lbldgvEstoqueBaixo.Location = new Point(0, 127);
            lbldgvEstoqueBaixo.MaximumSize = new Size(0, 35);
            lbldgvEstoqueBaixo.Name = "lbldgvEstoqueBaixo";
            lbldgvEstoqueBaixo.Size = new Size(984, 15);
            lbldgvEstoqueBaixo.TabIndex = 4;
            lbldgvEstoqueBaixo.Text = "Estoque baixo";
            lbldgvEstoqueBaixo.TextAlign = ContentAlignment.BottomLeft;
            //
            // FrmPrincipal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(dgvEstoqueBaixo);
            Controls.Add(lbldgvEstoqueBaixo);
            Controls.Add(tblIndicadores);
            Controls.Add(statusBar);
            Controls.Add(mnuPrincipal);
            KeyPreview = true;
            MainMenuStrip = mnuPrincipal;
            MinimumSize = new Size(1000, 600);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Papers Please - Menu Principal";
            WindowState = FormWindowState.Maximized;
            Activated += FrmPrincipal_Activated;
            Load += FrmPrincipal_Load;
            mnuPrincipal.ResumeLayout(false);
            mnuPrincipal.PerformLayout();
            statusBar.ResumeLayout(false);
            statusBar.PerformLayout();
            tblIndicadores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEstoqueBaixo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnuPrincipal;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem categoriasToolStripMenuItem;
        private ToolStripMenuItem produtosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem fornecedoresToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem usuáriosToolStripMenuItem;
        private ToolStripMenuItem vendasToolStripMenuItem;
        private ToolStripMenuItem comprasToolStripMenuItem;
        private ToolStripMenuItem estoqueToolStripMenuItem;
        private ToolStripMenuItem relatoriosToolStripMenuItem;
        private ToolStripMenuItem sistemaToolStripMenuItem;
        private StatusStrip statusBar;
        private ToolStripStatusLabel lblUsuario;
        private ToolStripStatusLabel lblData;
        private TableLayoutPanel tblIndicadores;
        private Componentes.CardIndicador cardVendasHoje;
        private Componentes.CardIndicador cardFatHoje;
        private Componentes.CardIndicador cardFatMes;
        private Componentes.CardIndicador cardEstoqueBaixo;
        private Componentes.CardIndicador cardPedidos;
        private DataGridView dgvEstoqueBaixo;
        private Label lbldgvEstoqueBaixo;
    }
}
