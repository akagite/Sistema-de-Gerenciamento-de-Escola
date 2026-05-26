using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Gerenciamento_de_Escola.Model
{
    internal class Aluno : Pessoa
    {
        public string Matricula { get; set; }
        public List<Decimal> Notas { get; set; } = new List<Decimal>();

        public Aluno(string nome, string cpf, DateTime dataNascimento, string matricula) : base(nome, cpf, dataNascimento)
        {
                Matricula = matricula;
                DataNascimento = dataNascimento;
                CPF = cpf;
                Nome = nome;
        }

        public void AdicionarNota(decimal nota)
        {
            if (nota >= 0 && nota <= 10)
            {
                Notas.Add(nota);
            }
        }
        public decimal CalcularMedia()
        {
            if (Notas.Count == 0)
                return 0;
            decimal soma = Notas.Sum();
            return soma / Notas.Count;
        }

        public string ObterSituacao()
        {
            decimal media = CalcularMedia();
            if (media >= 7)
                return "Aprovado";
            else if (media >= 5)
                return "Recuperação";
            else
                return "Reprovado";
        }

        public override void ExibirInfo()
        {
            Console.WriteLine($"Aluno: {Nome}");
            Console.WriteLine("Matrícula: " + Matricula);
            Console.WriteLine("Notas: " + string.Join(", ", Notas));
            Console.WriteLine("Média: " + CalcularMedia());
            Console.WriteLine("Situação: " + ObterSituacao());
        }
    }
}
