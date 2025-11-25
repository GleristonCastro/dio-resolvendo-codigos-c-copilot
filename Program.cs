using System;

namespace ResolvendoCodigos
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== Resolvendo Códigos C# com Copilot ===\n");
                Console.WriteLine("Escolha qual desafio deseja executar:");
                Console.WriteLine("1 - Concatenar Dados");
                Console.WriteLine("2 - Repetir Texto");
                Console.WriteLine("3 - Operações Matemáticas");
                Console.WriteLine("4 - Sair");
                Console.Write("\nDigite o número do desafio: ");

                string? escolha = Console.ReadLine();
                Console.WriteLine();

                switch (escolha)
                {
                    case "1":
                        ConcatenarDados.Executar();
                        break;
                    case "2":
                        RepetirTexto.Executar();
                        break;
                    case "3":
                        OperacoesMatematicas.Executar();
                        break;
                    case "4":
                        continuar = false;
                        Console.WriteLine("Encerrando o programa. Até logo!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                if (continuar && escolha != "4")
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }
            }
        }
    }
}
