using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoFinal_POO
{
    public partial class FrmListagem : Form
    {
        public FrmListagem()
        {
            InitializeComponent();
        }

        private void FrmListagem_Load(object sender, EventArgs e)
        {
            
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarAlunos();
        }
        private void CarregarAlunos()
        {
            // Busca a lista de alunos serializada em alunos_nextfit.xml
            var alunos = RepositorioAlunos.Carregar();

            // Zera antes e atribui a lista para o DataGridView montar as colunas e linhas
            dgvAlunos.DataSource = null;
            dgvAlunos.DataSource = alunos;

            if (dgvAlunos.Columns.Count == 0)
                return;

            dgvAlunos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlunos.ReadOnly = true;
            dgvAlunos.AllowUserToAddRows = false;
            dgvAlunos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (dgvAlunos.Columns["Nome"] != null)
                dgvAlunos.Columns["Nome"].HeaderText = "Nome";

            if (dgvAlunos.Columns["Cpf"] != null)
                dgvAlunos.Columns["Cpf"].HeaderText = "CPF";

            if (dgvAlunos.Columns["DataNascimento"] != null)
            {
                dgvAlunos.Columns["DataNascimento"].HeaderText = "Data de Nascimento";
                dgvAlunos.Columns["DataNascimento"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvAlunos.Columns["Telefone"] != null)
                dgvAlunos.Columns["Telefone"].HeaderText = "Telefone";

            if (dgvAlunos.Columns["Email"] != null)
                dgvAlunos.Columns["Email"].HeaderText = "E-mail";

            if (dgvAlunos.Columns["Plano"] != null)
                dgvAlunos.Columns["Plano"].HeaderText = "Plano";

            if (dgvAlunos.Columns["Valor"] != null)
            {
                dgvAlunos.Columns["Valor"].HeaderText = "Valor";
                dgvAlunos.Columns["Valor"].DefaultCellStyle.Format = "C2";
            }
        }

       
    }
}
