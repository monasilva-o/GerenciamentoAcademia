namespace GerenciamentoAcademia
{
    partial class FormsAlunos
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
            label1 = new Label();
            txtNome = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtCpf = new TextBox();
            txtTelefone = new TextBox();
            btnCadastrar = new Button();
            btnAlterar = new Button();
            btnExcluir = new Button();
            button4 = new Button();
            label4 = new Label();
            lstAlunos = new ListBox();
            cmbObjetivo = new ComboBox();
            btnListar = new Button();
            label5 = new Label();
            cmbPlano = new ComboBox();
            label6 = new Label();
            cmbInstrutor = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(99, 6);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(284, 27);
            txtNome.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 42);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 2;
            label2.Text = "CPF:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 75);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 3;
            label3.Text = "Telefone:";
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(99, 39);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(284, 27);
            txtCpf.TabIndex = 4;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(99, 72);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(284, 27);
            txtTelefone.TabIndex = 5;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(30, 233);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(94, 29);
            btnCadastrar.TabIndex = 8;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(148, 233);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(94, 29);
            btnAlterar.TabIndex = 9;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(30, 284);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(94, 29);
            btnExcluir.TabIndex = 10;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // button4
            // 
            button4.Location = new Point(148, 284);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 11;
            button4.Text = "Limpar";
            button4.UseVisualStyleBackColor = true;
            button4.Click += btnLimpar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 113);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 6;
            label4.Text = "Objetivo:";
            label4.Click += label4_Click;
            // 
            // lstAlunos
            // 
            lstAlunos.FormattingEnabled = true;
            lstAlunos.HorizontalScrollbar = true;
            lstAlunos.Location = new Point(477, 12);
            lstAlunos.Name = "lstAlunos";
            lstAlunos.Size = new Size(461, 264);
            lstAlunos.TabIndex = 12;
            lstAlunos.SelectedIndexChanged += lstAlunos_SelectedIndexChanged;
            // 
            // cmbObjetivo
            // 
            cmbObjetivo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbObjetivo.FormattingEnabled = true;
            cmbObjetivo.Items.AddRange(new object[] { "Aeróbico", "Condicionamento físico", "Emagrecimento", "Hipertrofia", "Mobilidade", "Reabilitação" });
            cmbObjetivo.Location = new Point(99, 110);
            cmbObjetivo.Name = "cmbObjetivo";
            cmbObjetivo.Size = new Size(284, 28);
            cmbObjetivo.TabIndex = 7;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(60, 337);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(144, 29);
            btnListar.TabIndex = 13;
            btnListar.Text = "Listar Alunos";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 149);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 14;
            label5.Text = "Plano:";
            // 
            // cmbPlano
            // 
            cmbPlano.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlano.FormattingEnabled = true;
            cmbPlano.Location = new Point(99, 146);
            cmbPlano.Name = "cmbPlano";
            cmbPlano.Size = new Size(284, 28);
            cmbPlano.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 185);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 16;
            label6.Text = "Instrutor:";
            // 
            // cmbInstrutor
            // 
            cmbInstrutor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInstrutor.FormattingEnabled = true;
            cmbInstrutor.Location = new Point(99, 182);
            cmbInstrutor.Name = "cmbInstrutor";
            cmbInstrutor.Size = new Size(284, 28);
            cmbInstrutor.TabIndex = 17;
            // 
            // FormsAlunos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 544);
            Controls.Add(cmbInstrutor);
            Controls.Add(label6);
            Controls.Add(cmbPlano);
            Controls.Add(label5);
            Controls.Add(btnListar);
            Controls.Add(cmbObjetivo);
            Controls.Add(lstAlunos);
            Controls.Add(label4);
            Controls.Add(button4);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnCadastrar);
            Controls.Add(txtTelefone);
            Controls.Add(txtCpf);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtNome);
            Controls.Add(label1);
            Name = "FormsAlunos";
            Text = "FormsAlunos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNome;
        private Label label2;
        private Label label3;
        private TextBox txtCpf;
        private TextBox txtTelefone;
        private Button btnCadastrar;
        private Button btnAlterar;
        private Button btnExcluir;
        private Button button4;
        private Label label4;
        private ListBox lstAlunos;
        private ComboBox cmbObjetivo;
        private Button btnListar;
        private Label label5;
        private ComboBox cmbPlano;
        private Label label6;
        private ComboBox cmbInstrutor;
    }
}