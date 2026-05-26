using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Gerenciamento_de_Escola.Model
{
    internal class Professor : Pessoa
    {
        public string SIAPE { get; set; }
        public string Disciplina { get; set; }
        public decimal Salario { get; set; }

        public Professor(string nome, string cpf, DateTime dataNascimento, string siape, string disciplina, decimal salario) : base(nome, cpf, dataNascimento)
        {
            SIAPE = siape;
            Disciplina = disciplina;
            Salario = salario;
        }

        public decimal AumentarSalario(decimal percentual)
        {
            Salario += Salario * percentual / 100;
            return Salario;
        }

        public override void ExibirInfo()
        {
            Console.WriteLine($"Professor: {Nome}");
            Console.WriteLine("SIAPE: " + SIAPE);
            Console.WriteLine("Disciplina: " + Disciplina);
            Console.WriteLine("Salário: " + Salario.ToString("C"));
        }
    }
}
