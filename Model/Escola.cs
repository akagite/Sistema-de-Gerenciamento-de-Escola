using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Gerenciamento_de_Escola.Model
{
    internal class Escola
    {
        public string Nome { get; set; }
        public string CNPJ { get; set; }

        List<Professor> Professores = new List<Professor>();
        List<Disciplina> Disciplinas = new List<Disciplina>();
        List<Aluno> Alunos = new List<Aluno>();

        public Escola(string nome, string cnpj)
        {
            Nome = nome;
            CNPJ = cnpj;
        }

        public void CadastrarAluno(Aluno aluno)
        {
            Alunos.Add(aluno);
            Console.WriteLine("Aluno cadastrado com sucesso!");
        }

        public void CadastrarProfessor(Professor professor)
        {
            Professores.Add(professor);
            Console.WriteLine("Professor cadastrado com sucesso!");
        }

        public Professor BuscarProfessor(string siape)
        {
            var professor = Professores.FirstOrDefault(p => p.SIAPE == siape);
            if (professor != null)
            {
                Console.WriteLine($"Professor encontrado: {professor.Nome}");
                return professor;
            }
            else
            {
                Console.WriteLine("Professor não encontrado.");
                return null;
            }
        }

        public void CadastrarDisciplina(string nome, string codigo, Professor professor)
        {
            Disciplina disciplina = new Disciplina(nome, codigo, professor);
            Disciplinas.Add(disciplina);
        }

        public void MatricularAlunoEmDisciplina(string matricula, string codigoDisciplina)
        {
            var aluno = Alunos.FirstOrDefault(a => a.Matricula == matricula);
            var disciplina = Disciplinas.FirstOrDefault(d => d.Codigo == codigoDisciplina);
            if (aluno != null && disciplina != null)
            {
                disciplina.AdicionarAluno(aluno);
            }
            else
            {
                Console.WriteLine("Aluno ou disciplina não encontrado.");
            }
        }

        public void RelatorioAlunos()
        {
            Console.WriteLine($"\n");
            Console.WriteLine("========================================");
            Console.WriteLine($"Relatório de Alunos da Escola {Nome}:");
            foreach (var aluno in Alunos)
            {
                aluno.ExibirInfo();
                Console.WriteLine("");
            }
        }

        public void RelatorioProfessores()
        {
            Console.WriteLine($"Relatório de Professores da Escola {Nome}:");
            foreach (var professor in Professores)
            {
                professor.ExibirInfo();
                Console.WriteLine();
            }
        }
        public void RelatorioDisciplinas()
        {
            Console.WriteLine($"Relatório de Disciplinas da Escola {Nome}:");
            foreach (var disciplina in Disciplinas)
            {
                Console.WriteLine($"Disciplina: {disciplina.Nome} (Código: {disciplina.Codigo})");
                Console.WriteLine($"Professor: {disciplina.Professor.Nome}");
                Console.WriteLine($"Média da disciplina: {disciplina.CalcularMediaDisciplina():F2}");
                Console.WriteLine();
            }
        }

        public void RelatorioAlunosSituacao()
        {
            Console.WriteLine("Relatório de Alunos por Situação");
            foreach (var aluno in Alunos)
            {
                Console.WriteLine($"Aluno: {aluno.Nome} (Matrícula: {aluno.Matricula}) - Situação: {aluno.ObterSituacao()}");
            }
        }

        public decimal CalcularFolhaPagamento()
        {
            Console.WriteLine("Folha de Pagamento dos Professores:");

            decimal total = Professores.Sum(p => p.Salario);
            Console.WriteLine($"Folha de Pagamento Total: {total:C}");
            return total;
        }

        public Aluno BuscarAluno(string matriculas)
        {
            var aluno = Alunos.FirstOrDefault(a => a.Matricula == matriculas);

            if (aluno != null)
            {
                Console.Write("Digite as notas (separadas por vírgula): ");
                string notas = Console.ReadLine();

                var notasLista = notas.Split(',').Select(n => decimal.Parse(n.Trim())).ToList();
                foreach (var nota in notasLista)
                {
                    aluno.AdicionarNota(nota);
                }

                return aluno;
            }
            else
            {
                Console.WriteLine("Aluno não encontrado.");
                return null;  
            }
        }
    }
}