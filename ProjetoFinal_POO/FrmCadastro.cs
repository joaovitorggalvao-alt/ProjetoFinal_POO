using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoFinal_POO
{
    public partial class FrmCadastro : Form
    {
        public FrmCadastro()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var alunos = RepositorioAlunos.Carregar();
            var aluno = alunos.Find(a => a.Cpf == mskCPF.Text);

            if (aluno != null)
            {
                txtNome.Text = aluno.Nome;
                dtpDataNasc.Value = aluno.DataNascimento;
                mskTelefone.Text = aluno.Telefone;
                txtEmail.Text = aluno.Email;
                cmbPlano.SelectedItem = aluno.Plano;
                txtValor.Text = aluno.Valor.ToString("F2");
            }
            else
            {
                MessageBox.Show("Aluno não encontrado com este CPF.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || !mskCPF.MaskFull)
            {
                MessageBox.Show("Preencha pelo menos o Nome e o CPF completo.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var alunos = RepositorioAlunos.Carregar();

            // Se já existir um aluno com esse CPF, atualiza; senão, adiciona novo
            var existente = alunos.Find(a => a.Cpf == mskCPF.Text);
            if (existente != null)
            {
                alunos.Remove(existente);
            }

            decimal.TryParse(txtValor.Text, out decimal valorPlano);

            Aluno novoAluno = new Aluno
            {
                Nome = txtNome.Text.Trim(),
                Cpf = mskCPF.Text,
                DataNascimento = dtpDataNasc.Value,
                Telefone = mskTelefone.Text,
                Email = txtEmail.Text.Trim(),
                Plano = cmbPlano.SelectedItem?.ToString() ?? "",
                Valor = valorPlano
            };

            alunos.Add(novoAluno);
            RepositorioAlunos.SalvarLista(alunos);

            MessageBox.Show("Aluno salvo com sucesso!", "Next Fit", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparCampos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var alunos = RepositorioAlunos.Carregar();
            var aluno = alunos.Find(a => a.Cpf == mskCPF.Text);

            if (aluno == null)
            {
                MessageBox.Show("Busque ou informe um CPF cadastrado para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacao = MessageBox.Show($"Deseja realmente excluir o aluno {aluno.Nome}?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacao == DialogResult.Yes)
            {
                alunos.Remove(aluno);
                RepositorioAlunos.SalvarLista(alunos);
                MessageBox.Show("Aluno excluído com sucesso!", "Next Fit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
            }
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            mskCPF.Clear();
            dtpDataNasc.Value = DateTime.Today;
            mskTelefone.Clear();
            txtEmail.Clear();
            cmbPlano.SelectedIndex = -1;
            txtValor.Clear();
        }

        private void FrmCadastro_Load(object sender, EventArgs e)
        {
            cmbPlano.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlano.Items.Clear();
            cmbPlano.Items.AddRange(new object[]
            {
        "Diária",
        "Mensal",
        "Trimestral",
        "Semestral",
        "Anual"
            });
        }

        private void cmbPlano_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPlano.SelectedItem == null)
            {
                txtValor.Clear();
                return;
            }

            string plano = cmbPlano.SelectedItem.ToString();
            decimal valor = 0m;

            switch (plano)
            {
                case "Diária":
                    valor = 25.00m;
                    break;
                case "Mensal":
                    valor = 90.00m;
                    break;
                case "Trimestral":
                    valor = 240.00m;
                    break;
                case "Semestral":
                    valor = 450.00m;
                    break;
                case "Anual":
                    valor = 840.00m;
                    break;
            }

            txtValor.Text = valor.ToString("F2");
        }

        
    }

}
