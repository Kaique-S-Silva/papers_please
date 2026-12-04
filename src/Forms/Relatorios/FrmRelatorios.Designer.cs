namespace papers_please.src.Forms.Relatorios
{
    partial class FrmRelatorios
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
            lblRelatorio = new Label();
            cboRelatorio = new ComboBox();
            lblDe = new Label();
            dtpInicio = new DateTimePicker();
            lblAte = new Label();
            dtpFim = new DateTimePicker();
            btnGerar = new Button();
            btnExportar = new Button();
            dgvRelatorio = new DataGridView();
            lblResumo = new Label();
            flpFiltro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).BeginInit();
            SuspendLayout();
            //
            // flpFiltro
            //
            flpFiltro.Controls.Add(lblRelatorio);
            flpFiltro.Controls.Add(cboRelatorio);
            flpFiltro.Controls.Add(lblDe);
            flpFiltro.Controls.Add(dtpInicio);
            flpFiltro.Controls.Add(lblAte);
            flpFiltro.Controls.Add(dtpFim);
            flpFiltro.Controls.Add(btnGerar);
            flpFiltro.Controls.Add(btnExportar);
            flpFiltro.Dock = DockStyle.Top;
            flpFiltro.Location = new Point(0, 0);
            flpFiltro.Name = "flpFiltro";
            flpFiltro.Padding = new Padding(5);
            flpFiltro.Size = new Size(940, 50);
            flpFiltro.TabIndex = 0;
            flpFiltro.WrapContents = false;
            //
            // lblRelatorio
            //
            lblRelatorio.AutoSize = true;
            lblRelatorio.Margin = new Padding(3, 12, 3, 0);
            lblRelatorio.Name = "lblRelatorio";
            lblRelatorio.TabIndex = 0;
            lblRelatorio.Text = "Relatório:";
            //
            // cboRelatorio
            //
            cboRelatorio.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRelatorio.Margin = new Padding(3, 8, 3, 3);
            cboRelatorio.Name = "cboRelatorio";
            cboRelatorio.Size = new Size(240, 23);
            cboRelatorio.TabIndex = 0;
            cboRelatorio.SelectedIndexChanged += cboRelatorio_SelectedIndexChanged;
            //
            // lblDe
            //
            lblDe.AutoSize = true;
            lblDe.Margin = new Padding(15, 12, 3, 0);
            lblDe.Name = "lblDe";
            lblDe.TabIndex = 0;
            lblDe.Text = "De:";
            //
            // dtpInicio
            //
            dtpInicio.Format = DateTimePickerFormat.Short;
            dtpInicio.Margin = new Padding(3, 8, 3, 3);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(110, 23);
            dtpInicio.TabIndex = 1;
            //
            // lblAte
            //
            lblAte.AutoSize = true;
            lblAte.Margin = new Padding(10, 12, 3, 0);
            lblAte.Name = "lblAte";
            lblAte.TabIndex = 0;
            lblAte.Text = "Até:";
            //
            // dtpFim
            //
            dtpFim.Format = DateTimePickerFormat.Short;
            dtpFim.Margin = new Padding(3, 8, 3, 3);
            dtpFim.Name = "dtpFim";
            dtpFim.Size = new Size(110, 23);
            dtpFim.TabIndex = 2;
            //
            // btnGerar
            //
            btnGerar.Margin = new Padding(15, 6, 3, 3);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new Size(90, 28);
            btnGerar.TabIndex = 3;
            btnGerar.Tag = "primario";
            btnGerar.Text = "Gerar";
            btnGerar.UseVisualStyleBackColor = true;
            btnGerar.Click += btnGerar_Click;
            //
            // btnExportar
            //
            btnExportar.Margin = new Padding(3, 6, 3, 3);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(90, 28);
            btnExportar.TabIndex = 4;
            btnExportar.Text = "Exportar CSV";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            //
            // dgvRelatorio
            //
            dgvRelatorio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRelatorio.Dock = DockStyle.Fill;
            dgvRelatorio.Location = new Point(0, 50);
            dgvRelatorio.Name = "dgvRelatorio";
            dgvRelatorio.Size = new Size(940, 480);
            dgvRelatorio.TabIndex = 1;
            dgvRelatorio.CellFormatting += dgvRelatorio_CellFormatting;
            //
            // lblResumo
            //
            lblResumo.Dock = DockStyle.Bottom;
            lblResumo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResumo.Location = new Point(0, 530);
            lblResumo.Name = "lblResumo";
            lblResumo.Padding = new Padding(8, 0, 8, 0);
            lblResumo.Size = new Size(940, 30);
            lblResumo.TabIndex = 2;
            lblResumo.TextAlign = ContentAlignment.MiddleLeft;
            //
            // FrmRelatorios
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 560);
            Controls.Add(dgvRelatorio);
            Controls.Add(lblResumo);
            Controls.Add(flpFiltro);
            MinimumSize = new Size(900, 400);
            Name = "FrmRelatorios";
            Text = "Relatórios";
            flpFiltro.ResumeLayout(false);
            flpFiltro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpFiltro;
        private Label lblRelatorio;
        private ComboBox cboRelatorio;
        private Label lblDe;
        private DateTimePicker dtpInicio;
        private Label lblAte;
        private DateTimePicker dtpFim;
        private Button btnGerar;
        private Button btnExportar;
        private DataGridView dgvRelatorio;
        private Label lblResumo;
    }
}
