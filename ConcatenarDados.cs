// Desafio 1, Concatenando Dados.
// Vamos receber dois dados diferentes do usuário e concatená-los em uma única string.

using System;

namespace ResolvendoCodigos
{
    public class ConcatenarDados
    {
        // Constantes para melhor visualização e alteração futura do código.
        private const string MENSAGEM_APRESENTACAO = "Bem-vindo ao programa de concatenação de dados!";
        private const string PRIMEIRA_MENSAGEM = "Insira um valor de sua escolha: ";
        private const string SEGUNDA_MENSAGEM = "Insira outro valor: ";

        public static void Executar()
        {
            // Primeira e segunda entrada do usuário.
            Console.WriteLine(MENSAGEM_APRESENTACAO);
            
            Console.Write(PRIMEIRA_MENSAGEM);
            string primeiroValor = Console.ReadLine() ?? string.Empty;
            
            Console.Write(SEGUNDA_MENSAGEM);
            string segundoValor = Console.ReadLine() ?? string.Empty;

            // Armazenamento da palavra concatenada com espaço no meio
            string palavraFormada = primeiroValor + " " + segundoValor;

            // Exibição do resultado.
            Console.WriteLine(palavraFormada);
        }
    }
}
