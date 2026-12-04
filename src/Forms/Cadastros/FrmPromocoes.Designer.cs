namespace papers_please.src.Forms.Cadastros
{
    partial class FrmPromocoes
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
            txtId = new TextBox();
            lblNome = new Label();
            txtNome = new TextBox();
            lblDescricao = new Label();
            txtDescricao = new TextBox();
            lblInicio = new Label();
            dtpInicio = new DateTimePicker();
            lblFim = new Label();
            dtpFim = new DateTimePicker();
            chkAtivo = new CheckBox();
            lblSituacao = new Label();
            btnProdutos = new Button();
            grpDados.SuspendLayout();
            tblCampos.SuspendLayout();
            SuspendLayout();
            //
            // grpDados
            //
            grpDados.Controls.Add(tblCampos);
            grpDados.Size = new Size(800, 190);
            grpDados.Text = "Dados da promoção";
            //
            // tblCampos
            //
            tblCampos.ColumnCount = 4;
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblCampos.Controls.Add(lblCodigo, 0, 0);
            tblCampos.Controls.Add(txtId, 1, 0);
            tblCampos.Controls.Add(lblNome, 0, 1);
            tblCampos.Controls.Add(txtNome, 1, 1);
            tblCampos.Controls.Add(lblDescricao, 0, 2);
            tblCampos.Controls.Add(txtDescricao, 1, 2);
            tblCampos.Controls.Add(lblInicio, 0, 3);
            tblCampos.Controls.Add(dtpInicio, 1, 3);
            tblCampos.Controls.Add(lblFim, 2, 3);
            tblCampos.Controls.Add(dtpFim, 3, 3);
            tblCampos.Controls.Add(chkAtivo, 1, 4);
            tblCampos.Controls.Add(lblSituacao, 2, 4);
            tblCampos.Controls.Add(btnProdutos, 3, 4);
            tblCampos.Dock = DockStyle.Fill;
            tblCampos.Location = new Point(3, 19);
            tblCampos.Name = "tblCampos";
            tblCampos.RowCount = 5;
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblCampos.Size = new Size(794, 168);
            tblCampos.TabIndex = 0;
            //
            // lblCodigo
            //
            lblCodigo.Dock = DockStyle.Fill;
            lblCodigo.Name = "lblCodigo";
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            lblCodigo.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtId
            //
            txtId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.TabIndex = 0;
            txtId.TabStop = false;
            //
            // lblNome
            //
            lblNome.Dock = DockStyle.Fill;
            lblNome.Name = "lblNome";
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome*:";
            lblNome.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtNome
            //
            txtNome.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblCampos.SetColumnSpan(txtNome, 3);
            txtNome.MaxLength = 100;
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Ex.: Volta às aulas";
            txtNome.TabIndex = 1;
            //
            // lblDescricao
            //
            lblDescricao.Dock = DockStyle.Fill;
            lblDescricao.Name = "lblDescricao";
            lblDescricao.TabIndex = 0;
            lblDescricao.Text = "Descrição:";
            lblDescricao.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtDescricao
            //
            txtDescricao.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tblCampos.SetColumnSpan(txtDescricao, 3);
            txtDescricao.MaxLength = 255;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.TabIndex = 2;
            //
            // lblInicio
            //
            lblInicio.Dock = DockStyle.Fill;
            lblInicio.Name = "lblInicio";
            lblInicio.TabIndex = 0;
            lblInicio.Text = "Início*:";
            lblInicio.TextAlign = ContentAlignment.MiddleRight;
            //
            // dtpInicio
            //
            dtpInicio.Anchor = AnchorStyles.Left;
            dtpInicio.Format = DateTimePickerFormat.Short;
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(120, 23);
            dtpInicio.TabIndex = 3;
            dtpInicio.ValueChanged += dtpPeriodo_ValueChanged;
            //
            // lblFim
            //
            lblFim.Dock = DockStyle.Fill;
            lblFim.Name = "lblFim";
            lblFim.TabIndex = 0;
            lblFim.Text = "Fim*:";
            lblFim.TextAlign = ContentAlignment.MiddleRight;
            //
            // dtpFim
            //
            dtpFim.Anchor = AnchorStyles.Left;
            dtpFim.Format = DateTimePickerFormat.Short;
            dtpFim.Name = "dtpFim";
            dtpFim.Size = new Size(120, 23);
            dtpFim.TabIndex = 4;
            dtpFim.ValueChanged += dtpPeriodo_ValueChanged;
            //
            // chkAtivo
            //
            chkAtivo.Anchor = AnchorStyles.Left;
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Name = "chkAtivo";
            chkAtivo.TabIndex = 5;
            chkAtivo.Text = "Ativa";
            chkAtivo.UseVisualStyleBackColor = true;
            chkAtivo.CheckedChanged += dtpPeriodo_ValueChanged;
            //
            // lblSituacao
            //
            lblSituacao.Dock = DockStyle.Fill;
            lblSituacao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSituacao.Name = "lblSituacao";
            lblSituacao.TabIndex = 0;
            lblSituacao.Text = "-";
            lblSituacao.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnProdutos
            //
            btnProdutos.Anchor = AnchorStyles.Left;
            btnProdutos.Name = "btnProdutos";
            btnProdutos.Size = new Size(90, 28);
            btnProdutos.TabIndex = 6;
            btnProdutos.Text = "Produtos...";
            btnProdutos.UseVisualStyleBackColor = true;
            btnProdutos.Click += btnProdutos_Click;
            //
            // FrmPromocoes
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Name = "FrmPromocoes";
            Text = "Cadastro de promoções";
            grpDados.ResumeLayout(false);
            tblCampos.ResumeLayout(false);
            tblCampos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblCampos;
        private Label lblCodigo;
        private TextBox txtId;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblDescricao;
        private TextBox txtDescricao;
        private Label lblInicio;
        private DateTimePicker dtpInicio;
        private Label lblFim;
        private DateTimePicker dtpFim;
        private CheckBox chkAtivo;
        private Label lblSituacao;
        private Button btnProdutos;
    }
}
