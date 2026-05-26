using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Gerenciamento_de_Escola.Model
{
    internal class Disciplina
    {
        public string Nome { get; set; }
        public string Codigo { get; set; }
        public Professor Professor { get; set; }

        public List<Aluno> Alunos = new List<Aluno>();

        public Disciplina(string nome, string codigo, Professor professor) 
        {
            Nome = nome;
            Codigo = codigo;
            Professor = professor;
        }

        public void AdicionarAluno(Aluno aluno)
        {
            Alunos.Add(aluno);
        }

        public void RemoverAluno(string matricula)
        {
            var aluno = Alunos.FirstOrDefault(a => a.Matricula == matricula);
            if (aluno != null)
            {
                Alunos.Remove(aluno);
            }
            else
            {
                Console.WriteLine("Aluno não encontrado.");
            }
        }

        public decimal CalcularMediaDisciplina()
        {
            if (Alunos.Count == 0)
                return 0;

            decimal total = Alunos.Sum(a => a.CalcularMedia());
            return total / Alunos.Count;
        }

        public void ListarAlunos()
        {
            Console.WriteLine($"Alunos da disciplina {Nome}:");
            foreach (var aluno in Alunos)
            {
                Console.WriteLine($"- {aluno.Nome} (Matrícula: {aluno.Matricula})");
            }
        }

        public List<Aluno> ListarAlunosPorSituacao(string situacao)
        {
            var alunos = Alunos.Where(a => a.ObterSituacao() == situacao).ToList();

            Console.WriteLine($"Alunos da disciplina {Nome} com situação {situacao}:");
            foreach (var aluno in alunos)
            {
                Console.WriteLine($"- {aluno.Nome} (Matrícula: {aluno.Matricula})");
            }

            return alunos;
        }
    }
}
