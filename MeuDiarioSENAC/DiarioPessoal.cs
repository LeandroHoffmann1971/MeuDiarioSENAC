using System;
using MySql.Data.MySqlClient;

namespace DiarioPessoalApp
{
    class DiarioPessoal
    {
        public MeuDiarioSENACContext db = new MeuDiarioSENACContext();

        public void Executar()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n=== Diário Pessoal ===");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("1 - Criar novo registro");
                Console.WriteLine("2 - Listar todos os registros");
                Console.WriteLine("3 - Buscar registro por ID");
                Console.WriteLine("4 - Deletar registro por ID");
                Console.WriteLine("5 - Sair\n");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Escolha uma opção: ");
                Console.ForegroundColor = ConsoleColor.White;

                string opcao = Console.ReadLine();
                Console.WriteLine("");

                switch (opcao)
                {
                    case "1": CriarRegistro(); break;
                    case "2": ListarRegistros(); break;
                    case "3": BuscarRegistroPorId(); break;
                    case "4": DeletarRegistroPorId(); break;
                    case "5": return;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

    }
}