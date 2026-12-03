namespace ProjetoFinal_POO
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            menuStrip1 = new MenuStrip();
            mnuCadastro = new ToolStripMenuItem();
            mnuListagem = new ToolStripMenuItem();
            mnuSair = new ToolStripMenuItem();
            mnuCascata = new ToolStripMenuItem();
            mnuHorinzontal = new ToolStripMenuItem();
            mnuVertical = new ToolStripMenuItem();
            cascataToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuCadastro, mnuListagem, mnuSair, mnuCascata });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1022, 28);
            menuStrip1.TabIndex = 5;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuCadastro
            // 
            mnuCadastro.Name = "mnuCadastro";
            mnuCadastro.Size = new Size(82, 24);
            mnuCadastro.Text = "&Cadastro";
            mnuCadastro.Click += mnuCadastro_Click;
            // 
            // mnuListagem
            // 
            mnuListagem.Name = "mnuListagem";
            mnuListagem.Size = new Size(83, 24);
            mnuListagem.Text = "&Listagem";
            mnuListagem.Click += mnuListagem_Click;
            // 
            // mnuSair
            // 
            mnuSair.Name = "mnuSair";
            mnuSair.Size = new Size(48, 24);
            mnuSair.Text = "&Sair";
            mnuSair.Click += mnuSair_Click;
            // 
            // mnuCascata
            // 
            mnuCascata.DropDownItems.AddRange(new ToolStripItem[] { mnuHorinzontal, mnuVertical, cascataToolStripMenuItem });
            mnuCascata.Name = "mnuCascata";
            mnuCascata.Size = new Size(74, 24);
            mnuCascata.Text = "&Cascata";
            // 
            // mnuHorinzontal
            // 
            mnuHorinzontal.Name = "mnuHorinzontal";
            mnuHorinzontal.Size = new Size(245, 26);
            mnuHorinzontal.Text = "Lado a lado &Horizontal";
            mnuHorinzontal.Click += mnuHorinzontal_Click;
            // 
            // mnuVertical
            // 
            mnuVertical.Name = "mnuVertical";
            mnuVertical.Size = new Size(245, 26);
            mnuVertical.Text = "Lado a lado &Vertical";
            mnuVertical.Click += mnuVertical_Click;
            // 
            // cascataToolStripMenuItem
            // 
            cascataToolStripMenuItem.Name = "cascataToolStripMenuItem";
            cascataToolStripMenuItem.Size = new Size(245, 26);
            cascataToolStripMenuItem.Text = "&Cascata";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1022, 453);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FrmPrincipal";
            Text = "Academia NEXTfit";
            
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuCadastro;
        private ToolStripMenuItem mnuListagem;
        private ToolStripMenuItem mnuSair;
        private ToolStripMenuItem mnuCascata;
        private ToolStripMenuItem mnuHorinzontal;
        private ToolStripMenuItem mnuVertical;
        private ToolStripMenuItem cascataToolStripMenuItem;
    }
}
