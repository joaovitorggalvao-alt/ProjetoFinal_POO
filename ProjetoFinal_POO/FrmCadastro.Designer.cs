namespace ProjetoFinal_POO
{
    partial class FrmCadastro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCadastro));
            kryptonGroupBox1 = new Krypton.Toolkit.KryptonGroupBox();
            txtEmail = new Krypton.Toolkit.KryptonTextBox();
            btnBuscar = new Krypton.Toolkit.KryptonButton();
            mskTelefone = new Krypton.Toolkit.KryptonMaskedTextBox();
            dtpDataNasc = new Krypton.Toolkit.KryptonDateTimePicker();
            mskCPF = new Krypton.Toolkit.KryptonMaskedTextBox();
            txtNome = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            lblDataNasc = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            lblNome = new Krypton.Toolkit.KryptonLabel();
            lblDadosPessoais = new Krypton.Toolkit.KryptonLabel();
            btnCancelar = new Krypton.Toolkit.KryptonButton();
            btnSalvar = new Krypton.Toolkit.KryptonButton();
            kryptonGroupBox2 = new Krypton.Toolkit.KryptonGroupBox();
            lblValor = new Krypton.Toolkit.KryptonLabel();
            txtValor = new Krypton.Toolkit.KryptonTextBox();
            cmbPlano = new Krypton.Toolkit.KryptonComboBox();
            lblPlano = new Krypton.Toolkit.KryptonLabel();
            lblDadosAcademia = new Krypton.Toolkit.KryptonLabel();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox1.Panel).BeginInit();
            kryptonGroupBox1.Panel.SuspendLayout();
            kryptonGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox2.Panel).BeginInit();
            kryptonGroupBox2.Panel.SuspendLayout();
            kryptonGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbPlano).BeginInit();
            SuspendLayout();
            // 
            // kryptonGroupBox1
            // 
            kryptonGroupBox1.Location = new Point(24, 28);
            kryptonGroupBox1.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Black;
            // 
            // kryptonGroupBox1.Panel
            // 
            kryptonGroupBox1.Panel.Controls.Add(txtEmail);
            kryptonGroupBox1.Panel.Controls.Add(btnBuscar);
            kryptonGroupBox1.Panel.Controls.Add(mskTelefone);
            kryptonGroupBox1.Panel.Controls.Add(dtpDataNasc);
            kryptonGroupBox1.Panel.Controls.Add(mskCPF);
            kryptonGroupBox1.Panel.Controls.Add(txtNome);
            kryptonGroupBox1.Panel.Controls.Add(kryptonLabel6);
            kryptonGroupBox1.Panel.Controls.Add(lblDataNasc);
            kryptonGroupBox1.Panel.Controls.Add(kryptonLabel4);
            kryptonGroupBox1.Panel.Controls.Add(kryptonLabel3);
            kryptonGroupBox1.Panel.Controls.Add(lblNome);
            kryptonGroupBox1.Panel.Controls.Add(lblDadosPessoais);
            kryptonGroupBox1.Size = new Size(513, 490);
            kryptonGroupBox1.StateCommon.Back.Color1 = Color.Black;
            kryptonGroupBox1.StateCommon.Back.Color2 = Color.Transparent;
            kryptonGroupBox1.StateCommon.Border.Color1 = Color.Black;
            kryptonGroupBox1.TabIndex = 0;
            kryptonGroupBox1.Values.Heading = "";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(181, 265);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(201, 27);
            txtEmail.TabIndex = 15;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(401, 120);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(87, 27);
            btnBuscar.StateCommon.Back.Color1 = Color.Gold;
            btnBuscar.TabIndex = 10;
            btnBuscar.Values.Text = "Buscar...";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // mskTelefone
            // 
            mskTelefone.Location = new Point(181, 222);
            mskTelefone.Mask = "(00) 0 0000-0000";
            mskTelefone.Name = "mskTelefone";
            mskTelefone.Size = new Size(201, 27);
            mskTelefone.TabIndex = 14;
            mskTelefone.Text = "(  )       -";
            // 
            // dtpDataNasc
            // 
            dtpDataNasc.Format = DateTimePickerFormat.Short;
            dtpDataNasc.Location = new Point(181, 172);
            dtpDataNasc.Name = "dtpDataNasc";
            dtpDataNasc.Size = new Size(201, 25);
            dtpDataNasc.TabIndex = 13;
            dtpDataNasc.ValueNullable = new DateTime(0L);
            // 
            // mskCPF
            // 
            mskCPF.Location = new Point(181, 120);
            mskCPF.Mask = "000.000.000-00";
            mskCPF.Name = "mskCPF";
            mskCPF.Size = new Size(201, 27);
            mskCPF.TabIndex = 12;
            mskCPF.Text = "   ,   ,   -";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(181, 74);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(201, 27);
            txtNome.TabIndex = 11;
            // 
            // kryptonLabel6
            // 
            kryptonLabel6.Location = new Point(13, 222);
            kryptonLabel6.Name = "kryptonLabel6";
            kryptonLabel6.Size = new Size(165, 24);
            kryptonLabel6.StateCommon.ShortText.Color1 = Color.White;
            kryptonLabel6.TabIndex = 7;
            kryptonLabel6.Values.Text = "Telefone para contato:";
            // 
            // lblDataNasc
            // 
            lblDataNasc.Location = new Point(13, 172);
            lblDataNasc.Name = "lblDataNasc";
            lblDataNasc.Size = new Size(154, 24);
            lblDataNasc.StateCommon.ShortText.Color1 = Color.White;
            lblDataNasc.TabIndex = 6;
            lblDataNasc.Values.Text = "Data de Nascimento:";
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(13, 265);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(110, 24);
            kryptonLabel4.StateCommon.ShortText.Color1 = Color.White;
            kryptonLabel4.TabIndex = 5;
            kryptonLabel4.Values.Text = "Digite o Email:";
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(13, 120);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(99, 24);
            kryptonLabel3.StateCommon.ShortText.Color1 = Color.White;
            kryptonLabel3.TabIndex = 4;
            kryptonLabel3.Values.Text = "Digite o CPF:";
            // 
            // lblNome
            // 
            lblNome.Location = new Point(13, 74);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(152, 24);
            lblNome.StateCommon.ShortText.Color1 = Color.White;
            lblNome.TabIndex = 3;
            lblNome.Values.Text = "Nome e Sobrenome:";
            // 
            // lblDadosPessoais
            // 
            lblDadosPessoais.Location = new Point(23, 19);
            lblDadosPessoais.Name = "lblDadosPessoais";
            lblDadosPessoais.Size = new Size(116, 24);
            lblDadosPessoais.StateCommon.LongText.Color1 = Color.Black;
            lblDadosPessoais.StateCommon.LongText.Color2 = Color.White;
            lblDadosPessoais.StateCommon.ShortText.Color1 = Color.White;
            lblDadosPessoais.TabIndex = 2;
            lblDadosPessoais.Values.Text = "Dados Pessoais";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(23, 414);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(217, 40);
            btnCancelar.StateCommon.Back.Color1 = Color.Gold;
            btnCancelar.TabIndex = 9;
            btnCancelar.Values.Text = "Excluir";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(267, 414);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(217, 40);
            btnSalvar.StateCommon.Back.Color1 = Color.Gold;
            btnSalvar.TabIndex = 8;
            btnSalvar.Values.Text = "Salvar";
            btnSalvar.Click += btnSalvar_Click;
            // 
            // kryptonGroupBox2
            // 
            kryptonGroupBox2.Location = new Point(559, 28);
            kryptonGroupBox2.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Black;
            // 
            // kryptonGroupBox2.Panel
            // 
            kryptonGroupBox2.Panel.Controls.Add(lblValor);
            kryptonGroupBox2.Panel.Controls.Add(txtValor);
            kryptonGroupBox2.Panel.Controls.Add(cmbPlano);
            kryptonGroupBox2.Panel.Controls.Add(lblPlano);
            kryptonGroupBox2.Panel.Controls.Add(lblDadosAcademia);
            kryptonGroupBox2.Panel.Controls.Add(btnSalvar);
            kryptonGroupBox2.Panel.Controls.Add(btnCancelar);
            kryptonGroupBox2.Size = new Size(510, 490);
            kryptonGroupBox2.StateCommon.Back.Color1 = Color.Black;
            kryptonGroupBox2.TabIndex = 1;
            kryptonGroupBox2.Values.Heading = "";
            // 
            // lblValor
            // 
            lblValor.Location = new Point(23, 141);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(114, 24);
            lblValor.StateCommon.ShortText.Color1 = Color.White;
            lblValor.TabIndex = 16;
            lblValor.Values.Text = "Valores planos:";
            // 
            // txtValor
            // 
            txtValor.Location = new Point(168, 141);
            txtValor.Name = "txtValor";
            txtValor.ReadOnly = true;
            txtValor.Size = new Size(189, 27);
            txtValor.TabIndex = 14;
            // 
            // cmbPlano
            // 
            cmbPlano.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlano.Location = new Point(168, 75);
            cmbPlano.Name = "cmbPlano";
            cmbPlano.Size = new Size(189, 26);
            cmbPlano.TabIndex = 13;
            cmbPlano.SelectedIndexChanged += cmbPlano_SelectedIndexChanged;
            // 
            // lblPlano
            // 
            lblPlano.Location = new Point(23, 74);
            lblPlano.Name = "lblPlano";
            lblPlano.Size = new Size(139, 24);
            lblPlano.StateCommon.ShortText.Color1 = Color.White;
            lblPlano.TabIndex = 12;
            lblPlano.Values.Text = "Planos disponíveis:";
            // 
            // lblDadosAcademia
            // 
            lblDadosAcademia.Location = new Point(23, 19);
            lblDadosAcademia.Name = "lblDadosAcademia";
            lblDadosAcademia.Size = new Size(147, 24);
            lblDadosAcademia.StateCommon.ShortText.Color1 = Color.White;
            lblDadosAcademia.TabIndex = 11;
            lblDadosAcademia.Values.Text = "Dados da Academia";
            // 
            // FrmCadastro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gold;
            ClientSize = new Size(1131, 547);
            Controls.Add(kryptonGroupBox2);
            Controls.Add(kryptonGroupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmCadastro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro do Aluno";
            Load += FrmCadastro_Load;
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox1.Panel).EndInit();
            kryptonGroupBox1.Panel.ResumeLayout(false);
            kryptonGroupBox1.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox1).EndInit();
            kryptonGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox2.Panel).EndInit();
            kryptonGroupBox2.Panel.ResumeLayout(false);
            kryptonGroupBox2.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox2).EndInit();
            kryptonGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cmbPlano).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox1;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox2;
        private Krypton.Toolkit.KryptonLabel lblDadosPessoais;
        private Krypton.Toolkit.KryptonLabel lblNome;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonLabel lblDataNasc;
        private Krypton.Toolkit.KryptonButton btnCancelar;
        private Krypton.Toolkit.KryptonButton btnSalvar;
        private Krypton.Toolkit.KryptonButton btnBuscar;
        private Krypton.Toolkit.KryptonLabel lblDadosAcademia;
        private Krypton.Toolkit.KryptonTextBox txtNome;
        private Krypton.Toolkit.KryptonMaskedTextBox mskCPF;
        private Krypton.Toolkit.KryptonTextBox kryptonTextBox2;
        private Krypton.Toolkit.KryptonDateTimePicker dtpDataNasc;
        private Krypton.Toolkit.KryptonTextBox txtEmail;
        private Krypton.Toolkit.KryptonMaskedTextBox mskTelefone;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonComboBox cmbPlano;
        private Krypton.Toolkit.KryptonLabel lblValor;
        private Krypton.Toolkit.KryptonLabel lblPlano
            ;
        private Krypton.Toolkit.KryptonTextBox txtValor;
    }
}