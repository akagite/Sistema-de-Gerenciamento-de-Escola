using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Gerenciamento_de_Escola.Model
{
    internal class Menu
    {
        private Escola escola;
        public Menu(Escola escola)
        {
            this.escola = escola ;
        }

        public void MenuAlunos()
        {
            bool voltarMenu = true;

            while (voltarMenu)
            {
                Console.WriteLine("\n===== GERENCIAMENTO DE ALUNOS =====");
                Console.WriteLine("1.1 Cadastrar aluno");
                Console.WriteLine("1.2 Listar alunos");
                Console.WriteLine("1.3 Adicionar nota");
                Console.WriteLine("1.4 Ver situação");
                Console.WriteLine("0. Voltar");
                Console.Write("Escolha: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        

                        Console.Write("Digite o nome do aluno: ");
                        string nome = Console.ReadLine();
                        Console.Write("Digite o CPF do aluno: ");
                        string cpf = Console.ReadLine();
                        Console.Write("Digite a data de nascimento do aluno (dd/MM/yyyy): ");
                        string dataNascimento = Console.ReadLine();
                        Console.Write("Digite a matrícula do aluno: ");
                        string matricula = Console.ReadLine();

                        Aluno aluno = new Aluno(nome, cpf, DateTime.ParseExact(dataNascimento, "dd/MM/yyyy", null), matricula);

                        escola.CadastrarAluno(aluno);
                        break;
                    case "2":
                        escola.RelatorioAlunos();
                        break;
                    case "3":
                        Console.Write("Digite a matrícula do aluno: ");
                        string matriculas = Console.ReadLine();

                        var alunoEncontrado = escola.BuscarAluno(matriculas);
                        if (alunoEncontrado != null)
                        {
                            
                        }
                        break;
                    case "4":
                        escola.RelatorioAlunosSituacao();
                        break;
                    case "0":
                        voltarMenu = false;
                        break;
                }
            }
        }

        public void MenuProfessores()
        {


            bool voltarMenu = true;

            while (voltarMenu)
            {
                Console.WriteLine("\n===== GERENCIAMENTO DE PROFESSORES =====");
                Console.WriteLine("2.1 Cadastrar professor");
                Console.WriteLine("2.2 Listar professores");
                Console.WriteLine("2.3 Aumentar salário");
                Console.WriteLine("0. Voltar");
                Console.Write("Escolha: ");
                string opcao = Console.ReadLine();

                switch(opcao)
                {
                    case "1":
                        Console.WriteLine("Digite o nome do professor: ");
                        string nome = Console.ReadLine();
                        Console.WriteLine("Digite o CPF do professor: ");
                        string CPF = Console.ReadLine();
                        Console.WriteLine("Digite a data de nascimento do professor (dd/MM/yyyy): ");
                        string dataNascimento = Console.ReadLine();
                        Console.WriteLine("Digite o SIAPE do professor: ");
                        string siape = Console.ReadLine();
                        Console.WriteLine("Digite a disciplina do professor: ");
                        string disciplina = Console.ReadLine();

                        Professor professor = new Professor(nome, CPF, DateTime.ParseExact(dataNascimento, "dd/MM/yyyy", null), siape, disciplina, 0);

                        escola.CadastrarProfessor(professor);
                        break; 
                    case "2":
                        escola.RelatorioProfessores();
                        break;
                        case "3":
                        // Lógica para aumentar salário do professor
                        break;
                    case "0":
                        voltarMenu = false;
                        break;
                }
            }
        }

        public void GerenciamentoDeDisciplinas()
        {
            bool voltarMenu = true;

            while (voltarMenu)
            {
                Console.WriteLine("\n===== GERENCIAMENTO DE DISCIPLINAS =====");
                Console.WriteLine("3.1 Cadastrar disciplina");
                Console.WriteLine("3.2 Listar disciplinas");
                Console.WriteLine("0. Voltar");
                Console.Write("Escolha: ");
                string opcao = Console.ReadLine();
                switch (opcao)
                {
                    case "1":
                        Console.WriteLine("Digite o nome da disciplina: ");
                        string nome = Console.ReadLine();
                        Console.WriteLine("Digite o código da disciplina: ");
                        string codigo = Console.ReadLine();
                        Console.WriteLine("Digite o SIAPE do professor responsável: ");
                        string siape = Console.ReadLine();

                        var professorResponsavel = escola.BuscarProfessor(siape);

                        if (professorResponsavel != null)
                        {
                            escola.CadastrarDisciplina(nome, codigo, professorResponsavel);
                            Console.WriteLine("Disciplina cadastrada com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Professor não encontrado.");
                        }
                        break;  
                    case "2":
                        escola.RelatorioDisciplinas();
                        break;
                    case "0":
                        voltarMenu = false;
                        break;
                }
            }
        }

        public void Relatorios()
        {

        }


    }
}
