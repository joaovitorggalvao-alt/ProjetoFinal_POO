using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoFinal_POO
{
    public class Aluno
    {
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public string Plano { get; set; }
        public decimal Valor { get; set; }

        // Construtor vazio obrigatório para serialização XML
        public Aluno() { }

        public Aluno(string nome, string cpf, DateTime dataNascimento, string telefone, string email, string plano, decimal valor)
        {
            Nome = nome;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            Telefone = telefone;
            Email = email;
            Plano = plano;
            Valor = valor;
        }
    }
}
