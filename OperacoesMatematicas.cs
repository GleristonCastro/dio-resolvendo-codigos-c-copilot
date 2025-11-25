// Desafio 3 - Operações Matemáticas Simples

// Descrição: Vamos solicitar como entrada dois números e depois vamos realizar uma operação simples entre eles.

using System;

namespace ResolvendoCodigos
{
    public class OperacoesMatematicas
    {
        // Constantes para melhor visualização e alteração futura do código.
        private const string MENSAGEM_APRESENTACAO = "Bem-vindo a nossa mini-calculadora!";
        private const string PRIMEIRA_MENSAGEM = "Insira um número qualquer: ";
        private const string SEGUNDA_MENSAGEM = "Insira outro número qualquer: ";
        private const string TERCEIRA_MENSAGEM = "Agora escolha a operação que deseja realizar (+, -, *, /): ";
        private const string MENSAGEM_RESULTADO = "O resultado da operação foi: ";

        public static void Executar()
        {
            // Apresentação
            Console.WriteLine(MENSAGEM_APRESENTACAO);

            // Três entradas do usuário. Sendo as duas primeiras valores decimais, e a terceira, o operador de cálculo.
            Console.Write(PRIMEIRA_MENSAGEM);
            double primeiroValor = double.Parse(Console.ReadLine() ?? "0");
            
            Console.Write(SEGUNDA_MENSAGEM);
            double segundoValor = double.Parse(Console.ReadLine() ?? "0");
            
            Console.Write(TERCEIRA_MENSAGEM);
            string operador = Console.ReadLine() ?? "+";
            
            double resultado = 0;

            // De acordo com o operador que o usuário escolher, irá realizar a operação matemática desejada,
            // e ao realizar a subtração, irá retornar o valor absoluto da subtração.
            switch (operador)
            {
                case "+":
                    resultado = primeiroValor + segundoValor;
                    break;
                case "-":
                    resultado = Math.Abs(primeiroValor - segundoValor);
                    break;
                case "*":
                    resultado = primeiroValor * segundoValor;
                    break;
                case "/":
                    resultado = primeiroValor / segundoValor;
                    break;
                default:
                    Console.WriteLine("Operador inválido!");
                    return;
            }

            // Impressão do resultado final.
            Console.WriteLine(MENSAGEM_RESULTADO + resultado);
        }
    }
}
