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
            kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            lblNome = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            kryptonGroupBox2 = new Krypton.Toolkit.KryptonGroupBox();
            lblDataNasc = new Krypton.Toolkit.KryptonLabel();
            kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox1.Panel).BeginInit();
            kryptonGroupBox1.Panel.SuspendLayout();
            kryptonGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox2.Panel).BeginInit();
            kryptonGroupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonGroupBox1
            // 
            kryptonGroupBox1.Location = new Point(24, 28);
            kryptonGroupBox1.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Black;
            // 
            // kryptonGroupBox1.Panel
            // 
            kryptonGroupBox1.Panel.Controls.Add(kryptonLabel6);
            kryptonGroupBox1.Panel.Controls.Add(lblDataNasc);
            kryptonGroupBox1.Panel.Controls.Add(kryptonLabel4);
            kryptonGroupBox1.Panel.Controls.Add(kryptonLabel3);
            kryptonGroupBox1.Panel.Controls.Add(lblNome);
            kryptonGroupBox1.Panel.Controls.Add(kryptonLabel1);
            kryptonGroupBox1.Size = new Size(513, 490);
            kryptonGroupBox1.StateCommon.Back.Color1 = Color.Black;
            kryptonGroupBox1.StateCommon.Back.Color2 = Color.Transparent;
            kryptonGroupBox1.StateCommon.Border.Color1 = Color.Black;
            kryptonGroupBox1.TabIndex = 0;
            kryptonGroupBox1.Values.Heading = "";
            // 
            // kryptonLabel4
            // 
            kryptonLabel4.Location = new Point(13, 164);
            kryptonLabel4.Name = "kryptonLabel4";
            kryptonLabel4.Size = new Size(51, 24);
            kryptonLabel4.StateCommon.ShortText.Color1 = Color.White;
            kryptonLabel4.TabIndex = 5;
            kryptonLabel4.Values.Text = "Email:";
            // 
            // kryptonLabel3
            // 
            kryptonLabel3.Location = new Point(13, 134);
            kryptonLabel3.Name = "kryptonLabel3";
            kryptonLabel3.Size = new Size(41, 24);
            kryptonLabel3.StateCommon.ShortText.Color1 = Color.White;
            kryptonLabel3.TabIndex = 4;
            kryptonLabel3.Values.Text = "CPF:";
            // 
            // lblNome
            // 
            lblNome.Location = new Point(13, 74);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(57, 24);
            lblNome.StateCommon.ShortText.Color1 = Color.White;
            lblNome.TabIndex = 3;
            lblNome.Values.Text = "Nome:";
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(23, 19);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(116, 24);
            kryptonLabel1.StateCommon.LongText.Color1 = Color.Black;
            kryptonLabel1.StateCommon.LongText.Color2 = Color.White;
            kryptonLabel1.StateCommon.ShortText.Color1 = Color.White;
            kryptonLabel1.TabIndex = 2;
            kryptonLabel1.Values.Text = "Dados Pessoais";
            // 
            // kryptonGroupBox2
            // 
            kryptonGroupBox2.Location = new Point(559, 28);
            kryptonGroupBox2.PaletteMode = Krypton.Toolkit.PaletteMode.Office2007Black;
            kryptonGroupBox2.Size = new Size(510, 490);
            kryptonGroupBox2.StateCommon.Back.Color1 = Color.Black;
            kryptonGroupBox2.TabIndex = 1;
            kryptonGroupBox2.Values.Heading = "";
            // 
            // lblDataNasc
            // 
            lblDataNasc.Location = new Point(13, 104);
            lblDataNasc.Name = "lblDataNasc";
            lblDataNasc.Size = new Size(154, 24);
            lblDataNasc.StateCommon.ShortText.Color1 = Color.White;
            lblDataNasc.TabIndex = 6;
            lblDataNasc.Values.Text = "Data de Nascimento:";
            // 
            // kryptonLabel6
            // 
            kryptonLabel6.Location = new Point(13, 194);
            kryptonLabel6.Name = "kryptonLabel6";
            kryptonLabel6.Size = new Size(165, 24);
            kryptonLabel6.StateCommon.ShortText.Color1 = Color.White;
            kryptonLabel6.TabIndex = 7;
            kryptonLabel6.Values.Text = "Telefone para contato:";
            // 
            // FrmCadastro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 547);
            Controls.Add(kryptonGroupBox2);
            Controls.Add(kryptonGroupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmCadastro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro do Aluno";
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox1.Panel).EndInit();
            kryptonGroupBox1.Panel.ResumeLayout(false);
            kryptonGroupBox1.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox1).EndInit();
            kryptonGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox2.Panel).EndInit();
            ((System.ComponentModel.ISupportInitialize)kryptonGroupBox2).EndInit();
            kryptonGroupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox1;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonLabel lblNome;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonLabel lblDataNasc;
    }
}