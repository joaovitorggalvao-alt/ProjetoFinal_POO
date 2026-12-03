namespace ProjetoFinal_POO
{
    public partial class FrmPrincipal : Form
    {
        private bool isDarkMode = true;

        public FrmPrincipal()
        {
            InitializeComponent();

            AplicarTema(this, isDarkMode);
            AplicarTemaMenuStrip(menuStrip1, isDarkMode);
        }

        private void mnuSair_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "Deseja realmente sair do sistema?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void mnuListagem_Click(object sender, EventArgs e)
        {
            FrmListagem telaListagem = new FrmListagem();
            telaListagem.MdiParent = this;
            AplicarTema(telaListagem, isDarkMode);
            telaListagem.Show();
        }

        private void mnuCadastro_Click(object sender, EventArgs e)
        {
            Form? formExistente = Application.OpenForms["FrmCadastro"];

            if (formExistente != null)
            {
                formExistente.BringToFront();
                formExistente.Focus();
            }
            else
            {
                FrmCadastro telaCadastro = new FrmCadastro();
                telaCadastro.MdiParent = this;
                AplicarTema(telaCadastro, isDarkMode);
                telaCadastro.Show();
            }
        }

        private void cascataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);

        }

        private void mnuHorinzontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void AplicarTema(Control container, bool dark)
        {
            Color fundoForm = dark ? Color.FromArgb(18, 18, 18) : Color.FromArgb(244, 246, 249);
            Color fundoCard = dark ? Color.FromArgb(30, 30, 36) : Color.White;
            Color fundoInput = dark ? Color.FromArgb(40, 40, 48) : Color.FromArgb(250, 250, 252);
            Color corTexto = dark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(31, 41, 55);

            if (container is Form)
                container.BackColor = fundoForm;

            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is MdiClient mdiClient)
                {
                    mdiClient.BackColor = fundoForm;
                }
                else if (ctrl is Panel)
                {
                    ctrl.BackColor = fundoCard;
                }
                else if (ctrl is Label && ctrl.Tag?.ToString() != "destaque")
                {
                    ctrl.ForeColor = corTexto;
                }
                else if (ctrl is TextBox || ctrl is ComboBox || ctrl is MaskedTextBox)
                {
                    ctrl.BackColor = fundoInput;
                    ctrl.ForeColor = corTexto;
                }

                if (ctrl.HasChildren)
                {
                    AplicarTema(ctrl, dark);
                }
            }
        }

        private void AplicarTemaMenuStrip(MenuStrip menu, bool dark)
        {
            if (!dark)
            {
                menu.Renderer = new ToolStripProfessionalRenderer();
                menu.BackColor = SystemColors.Control;
                menu.ForeColor = SystemColors.ControlText;
            }
            else
            {
                menu.BackColor = Color.FromArgb(24, 24, 28);
                menu.ForeColor = Color.FromArgb(240, 240, 240);
                menu.Renderer = new ToolStripProfessionalRenderer(new DarkColorTable());
            }

            foreach (ToolStripItem item in menu.Items)
            {
                AplicarCorItem(item, dark);
            }
        }

        private void AplicarCorItem(ToolStripItem item, bool dark)
        {
            item.ForeColor = dark ? Color.FromArgb(240, 240, 240) : SystemColors.ControlText;
            if (item is ToolStripMenuItem menuItem)
            {
                foreach (ToolStripItem subItem in menuItem.DropDownItems)
                {
                    AplicarCorItem(subItem, dark);
                }
            }
        }

        private class DarkColorTable : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => Color.FromArgb(24, 24, 28);
            public override Color MenuStripGradientEnd => Color.FromArgb(24, 24, 28);
            public override Color ToolStripDropDownBackground => Color.FromArgb(30, 30, 36);
            public override Color ImageMarginGradientBegin => Color.FromArgb(30, 30, 36);
            public override Color ImageMarginGradientMiddle => Color.FromArgb(30, 30, 36);
            public override Color ImageMarginGradientEnd => Color.FromArgb(30, 30, 36);
            public override Color MenuItemSelected => Color.FromArgb(45, 45, 55);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(45, 45, 55);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(45, 45, 55);
            public override Color MenuItemPressedGradientBegin => Color.FromArgb(0, 180, 95);
            public override Color MenuItemPressedGradientEnd => Color.FromArgb(0, 180, 95);
            public override Color MenuItemBorder => Color.FromArgb(70, 70, 85);
            public override Color SeparatorDark => Color.FromArgb(60, 60, 72);
            public override Color SeparatorLight => Color.FromArgb(60, 60, 72);
        }

        
    }
}