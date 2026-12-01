namespace papers_please.src.Forms.Cadastros
{
    partial class FrmCadastroBase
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
            grpDados = new GroupBox();
            flpBotoes = new FlowLayoutPanel();
            btnNovo = new Button();
            btnSalvar = new Button();
            btnExcluir = new Button();
            btnCancelar = new Button();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            chkMostrarInativos = new CheckBox();
            dgvRegistros = new DataGridView();
            flpBotoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).BeginInit();
            SuspendLayout();
            //
            // grpDados
            //
            grpDados.Dock = DockStyle.Top;
            grpDados.Location = new Point(0, 0);
            grpDados.Name = "grpDados";
            grpDados.Padding = new Padding(5);
            grpDados.Size = new Size(927, 150);
            grpDados.TabIndex = 0;
            grpDados.TabStop = false;
            grpDados.Text = "Dados";
            //
            // flpBotoes
            //
            flpBotoes.Controls.Add(btnNovo);
            flpBotoes.Controls.Add(btnSalvar);
            flpBotoes.Controls.Add(btnExcluir);
            flpBotoes.Controls.Add(btnCancelar);
            flpBotoes.Controls.Add(lblBuscar);
            flpBotoes.Controls.Add(txtBuscar);
            flpBotoes.Controls.Add(chkMostrarInativos);
            flpBotoes.Dock = DockStyle.Top;
            flpBotoes.Location = new Point(0, 150);
            flpBotoes.Name = "flpBotoes";
            flpBotoes.Padding = new Padding(5);
            flpBotoes.Size = new Size(927, 42);
            flpBotoes.TabIndex = 1;
            flpBotoes.WrapContents = false;
            //
            // btnNovo
            //
            btnNovo.Location = new Point(8, 8);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(90, 28);
            btnNovo.TabIndex = 0;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            //
            // btnSalvar
            //
            btnSalvar.Location = new Point(104, 8);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(90, 28);
            btnSalvar.TabIndex = 1;
            btnSalvar.Tag = "primario";
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            //
            // btnExcluir
            //
            btnExcluir.Location = new Point(200, 8);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(90, 28);
            btnExcluir.TabIndex = 2;
            btnExcluir.Tag = "perigo";
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            //
            // btnCancelar
            //
            btnCancelar.Location = new Point(296, 8);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(90, 28);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            //
            // lblBuscar
            //
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(419, 13);
            lblBuscar.Margin = new Padding(30, 8, 3, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(45, 15);
            lblBuscar.TabIndex = 4;
            lblBuscar.Text = "Buscar:";
            //
            // txtBuscar
            //
            txtBuscar.Location = new Point(470, 8);
            txtBuscar.Margin = new Padding(3, 3, 3, 3);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Digite para pesquisar";
            txtBuscar.Size = new Size(200, 23);
            txtBuscar.TabIndex = 5;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            //
            // chkMostrarInativos
            //
            chkMostrarInativos.AutoSize = true;
            chkMostrarInativos.Location = new Point(683, 11);
            chkMostrarInativos.Margin = new Padding(10, 6, 3, 0);
            chkMostrarInativos.Name = "chkMostrarInativos";
            chkMostrarInativos.Size = new Size(113, 19);
            chkMostrarInativos.TabIndex = 6;
            chkMostrarInativos.Text = "Mostrar inativos";
            chkMostrarInativos.UseVisualStyleBackColor = true;
            chkMostrarInativos.CheckedChanged += chkMostrarInativos_CheckedChanged;
            //
            // dgvRegistros
            //
            dgvRegistros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRegistros.Dock = DockStyle.Fill;
            dgvRegistros.Location = new Point(0, 192);
            dgvRegistros.Name = "dgvRegistros";
            dgvRegistros.Size = new Size(927, 252);
            dgvRegistros.TabIndex = 2;
            dgvRegistros.SelectionChanged += dgvRegistros_SelectionChanged;
            //
            // FrmCadastroBase
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(927, 444);
            // Ordem importa para o Dock: a grade (Fill) precisa ser adicionada primeiro
            // para ficar à frente e ocupar só o espaço que sobra abaixo das barras.
            Controls.Add(dgvRegistros);
            Controls.Add(flpBotoes);
            Controls.Add(grpDados);
            MinimumSize = new Size(800, 400);
            Name = "FrmCadastroBase";
            Text = "Cadastro";
            flpBotoes.ResumeLayout(false);
            flpBotoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // "protected" para que os formulários filhos possam usar e ajustar estes controles
        // (no designer e no código). Ex.: o filho coloca os próprios campos dentro de grpDados.
        protected GroupBox grpDados;
        protected FlowLayoutPanel flpBotoes;
        protected Button btnNovo;
        protected Button btnSalvar;
        protected Button btnExcluir;
        protected Button btnCancelar;
        protected Label lblBuscar;
        protected TextBox txtBuscar;
        protected CheckBox chkMostrarInativos;
        protected DataGridView dgvRegistros;
    }
}
