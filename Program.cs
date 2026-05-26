using Sistema_de_Gerenciamento_de_Escola.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Gerenciamento_de_Escola
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Escola escola = new Escola("Minha Escola", "123.456.789-00");
            Menu menu = new Menu(escola);

            bool executando = true;

            while (executando)
            {
                Console.WriteLine("\n===== MENU PRINCIPAL =====");
                Console.WriteLine("1. Gerenciamento de Alunos");
                Console.WriteLine("2. Gerenciamento de Professores");
                Console.WriteLine("3. Gerenciamento de Disciplinas");
                Console.WriteLine("4. Relatórios");
                Console.WriteLine("5. Sair");
                Console.Write("Escolha: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        menu.MenuAlunos();
                        break;
                    case "2":
                        menu.MenuProfessores();
                        break;
                    case "3":
                        menu.GerenciamentoDeDisciplinas();
                        break;
                    case "4":
                        menu.Relatorios();
                        break;
                    case "5":
                        executando = false;
                        break;
                }
            }
        }
    }
}
