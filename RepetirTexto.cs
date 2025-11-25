// Desafio 2 - Repetindo Textos

// Descrição: Agora vamos solicitar uma string e um número inteiro como entrada. 
// Depois teremos que retornar a string repetindo o número de vezes informado.

using System;

namespace ResolvendoCodigos
{
    public class RepetirTexto
    {
        // Constantes para melhor visualização e alteração futura do código.
        private const string MENSAGEM_APRESENTACAO = "Bem-vindo ao programa de repetição de texto!";
        private const string PRIMEIRA_MENSAGEM = "Insira a palavra que deseja repetir: ";
        private const string SEGUNDA_MENSAGEM = "Insira a quantidade de vezes que deseja repetir a palavra: ";

        public static void Executar()
        {
            // Apresentação
            Console.WriteLine(MENSAGEM_APRESENTACAO);

            // Primeira e segunda entrada do usuário. Sendo a segunda, convertida em inteiro.
            Console.Write(PRIMEIRA_MENSAGEM);
            string primeiroValor = Console.ReadLine() ?? string.Empty;
            
            Console.Write(SEGUNDA_MENSAGEM);
            int segundoValor = int.Parse(Console.ReadLine() ?? "1");

            // Repetição da string pelo número inteiro, com um espaço entre as repetições.
            string palavraFormada = string.Empty;
            for (int i = 0; i < segundoValor; i++)
            {
                palavraFormada += primeiroValor + " ";
            }

            // Impressão do resultado final.
            Console.WriteLine(palavraFormada);
        }
    }
}
