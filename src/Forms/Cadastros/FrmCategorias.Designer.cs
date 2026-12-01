namespace papers_please.src.Forms.Cadastros
{
    partial class FrmCategorias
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
            chkAtivo = new CheckBox();
            grpDados.SuspendLayout();
            tblCampos.SuspendLayout();
            SuspendLayout();
            // 
            // grpDados
            // 
            grpDados.Controls.Add(tblCampos);
            grpDados.Text = "Dados da categoria";
            // 
            // tblCampos
            // 
            tblCampos.ColumnCount = 2;
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCampos.Controls.Add(lblCodigo, 0, 0);
            tblCampos.Controls.Add(txtId, 1, 0);
            tblCampos.Controls.Add(lblNome, 0, 1);
            tblCampos.Controls.Add(txtNome, 1, 1);
            tblCampos.Controls.Add(lblDescricao, 0, 2);
            tblCampos.Controls.Add(txtDescricao, 1, 2);
            tblCampos.Controls.Add(chkAtivo, 1, 3);
            tblCampos.Dock = DockStyle.Fill;
            tblCampos.Location = new Point(5, 21);
            tblCampos.Name = "tblCampos";
            tblCampos.RowCount = 4;
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.Size = new Size(917, 124);
            tblCampos.TabIndex = 0;
            // 
            // lblCodigo
            // 
            lblCodigo.Dock = DockStyle.Fill;
            lblCodigo.Location = new Point(3, 0);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(94, 30);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            lblCodigo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtId
            // 
            txtId.Location = new Point(103, 3);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 6;
            txtId.TabStop = false;
            // 
            // lblNome
            // 
            lblNome.Dock = DockStyle.Fill;
            lblNome.Location = new Point(3, 30);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(94, 30);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome*:";
            lblNome.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtNome
            // 
            txtNome.Dock = DockStyle.Fill;
            txtNome.Location = new Point(103, 33);
            txtNome.MaxLength = 60;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(811, 23);
            txtNome.TabIndex = 2;
            // 
            // lblDescricao
            // 
            lblDescricao.Dock = DockStyle.Fill;
            lblDescricao.Location = new Point(3, 60);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(94, 30);
            lblDescricao.TabIndex = 3;
            lblDescricao.Text = "Descrição:";
            lblDescricao.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDescricao
            // 
            txtDescricao.Dock = DockStyle.Fill;
            txtDescricao.Location = new Point(103, 63);
            txtDescricao.MaxLength = 200;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(811, 23);
            txtDescricao.TabIndex = 4;
            // 
            // chkAtivo
            // 
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Location = new Point(103, 93);
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(53, 19);
            chkAtivo.TabIndex = 5;
            chkAtivo.Text = "Ativa";
            chkAtivo.UseVisualStyleBackColor = true;
            // 
            // FrmCategorias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(927, 444);
            Name = "FrmCategorias";
            Text = "Cadastro de categorias";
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
        private CheckBox chkAtivo;
    }
}
