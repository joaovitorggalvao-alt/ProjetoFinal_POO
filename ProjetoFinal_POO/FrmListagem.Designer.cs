namespace ProjetoFinal_POO
{
    partial class FrmListagem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmListagem));
            dgvAlunos = new Krypton.Toolkit.KryptonDataGridView();
            btnAtualizar = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)dgvAlunos).BeginInit();
            SuspendLayout();
            // 
            // dgvAlunos
            // 
            dgvAlunos.AllowUserToAddRows = false;
            dgvAlunos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlunos.BorderStyle = BorderStyle.None;
            dgvAlunos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlunos.Location = new Point(0, 0);
            dgvAlunos.Name = "dgvAlunos";
            dgvAlunos.ReadOnly = true;
            dgvAlunos.RowHeadersWidth = 51;
            dgvAlunos.Size = new Size(1047, 519);
            dgvAlunos.StateCommon.Background.Color1 = SystemColors.ControlDarkDark;
            dgvAlunos.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            dgvAlunos.TabIndex = 0;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(417, 447);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(181, 59);
            btnAtualizar.StateCommon.Back.Color1 = Color.Black;
            btnAtualizar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnAtualizar.TabIndex = 1;
            btnAtualizar.Values.Text = "ATUALIZAR";
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // FrmListagem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1045, 518);
            Controls.Add(btnAtualizar);
            Controls.Add(dgvAlunos);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmListagem";
            Text = "Listagem dos Alunos";
            Load += FrmListagem_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAlunos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonDataGridView dgvAlunos;
        private Krypton.Toolkit.KryptonButton btnAtualizar;
    }
}