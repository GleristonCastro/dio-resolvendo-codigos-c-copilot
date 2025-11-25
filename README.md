# 🚀 Resolvendo Códigos C# com o Copilot

Projeto desenvolvido para resolver os desafios de código da [DIO](https://web.dio.me/) utilizando C# e boas práticas de programação.

## 📋 Descrição

Este repositório contém três desafios práticos que demonstram conceitos fundamentais de programação em C#, incluindo entrada e saída de dados, operações com strings e estruturas de controle.

## 🎯 Desafios

### 🔗 Desafio 1 - Concatenando Dados

**Descrição:** Vamos receber dois dados diferentes do usuário e concatená-los em uma única string.

**Resolução:** Quando um usuário fornece dois dados, podendo ser diferentes ou qualquer tipo de informação como string (textos), números (inteiros ou decimais), devemos tratar esses dados antes de realizar a ação desejada. Em C#, utilizamos `Console.ReadLine()` que já retorna uma string, facilitando o processo de concatenação.

Criei duas variáveis: `primeiroValor` e `segundoValor`, para distinguir facilmente as variáveis dentro do código. O ideal é criar constantes para as mensagens exibidas ao usuário, facilitando futuras manutenções e deixando o código mais organizado.

Utilizei o método `Console.ReadLine()` nas variáveis mencionadas anteriormente, com uma mensagem orientando o usuário sobre o que deve ser feito de maneira intuitiva. O operador null-coalescing (`??`) garante que, caso não haja entrada, uma string vazia será atribuída, evitando exceções.

Para finalizar o código, o método `Console.WriteLine()` é utilizado para exibir o resultado final. A concatenação é armazenada em uma nova variável chamada `palavraFormada`, com a adição de um espaço entre as duas palavras, tornando o resultado mais legível.

### 🔄 Desafio 2 - Repetindo Textos

**Descrição:** Agora vamos solicitar uma string e um número inteiro como entrada. Depois teremos que retornar a string repetindo o número de vezes informado.

**Solução:** Um desafio simples, mas que pode ocasionar erros se não tratado corretamente, principalmente por envolver um valor numérico de entrada.

Como na solução anterior, criei duas variáveis para armazenar os valores do usuário. Porém, no lugar de definir a variável `segundoValor` como string, a defini como um número inteiro utilizando `int.Parse()`. Isso é necessário porque: primeiro, repetições não podem ser parciais (como repetir uma palavra 2.5 vezes); segundo, como utilizamos um laço de repetição `for` para repetir a string, o valor precisa ser um número inteiro.

Implementei os mesmos cuidados feitos anteriormente, incluindo o bônus de adicionar um espaço entre cada palavra repetida, melhorando a legibilidade do resultado.

### ➗ Desafio 3 - Operações Matemáticas Simples

**Descrição:** Vamos solicitar como entrada dois números e depois vamos realizar uma operação simples entre eles.

**Solução:** Diferente dos desafios anteriores, agora o usuário irá inserir três valores: dois números para realizar uma operação matemática e um operador que define qual operação será executada.

Declarei as variáveis `primeiroValor` e `segundoValor` como números decimais utilizando o tipo `double`, permitindo que o usuário insira tanto números inteiros quanto decimais. A variável `operador` é do tipo string, visto que o operador será inserido como um caractere (+, -, \*, /).

Utilizei a estrutura `switch` para determinar qual operação será executada, deixando o código mais limpo e organizado comparado a múltiplos `if/else`. Adicionalmente, ao realizar a subtração, utilizo `Math.Abs()` para retornar o valor absoluto, conforme especificado no desafio.

Por fim, o método `Console.WriteLine()` exibe o resultado final, concatenando a mensagem com o valor do resultado.

## 💻 Conceitos Utilizados

- ✅ Variáveis e Constantes
- ✅ Operadores
- ✅ Laços de repetição (`for`)
- ✅ Estruturas de decisões (`switch`)
- ✅ Funções/Métodos
- ✅ Classes e Objetos
- ✅ Namespaces
- ✅ Tratamento de entrada de dados

## 🚀 Como Executar

### Pré-requisitos

- .NET SDK instalado (versão 6.0 ou superior)

### Passos para execução

1. Clone ou baixe o repositório
2. Navegue até a pasta do projeto:

   ```bash
   cd resolvendo-codigos-c-copilot-main
   ```

3. Compile e execute o projeto:

   ```bash
   dotnet run
   ```

### Alternativa - Usando Visual Studio

Se preferir usar o Visual Studio ou Visual Studio Code:

1. Abra o arquivo `ResolvendoCodigos.sln`
2. Pressione F5 para compilar e executar

### Alternativa - Compilação manual

Se preferir compilar manualmente:

```bash
csc /out:ResolvendoCodigos.exe Program.cs ConcatenarDados.cs RepetirTexto.cs OperacoesMatematicas.cs
./ResolvendoCodigos.exe
```

## 📤 Saída Esperada

```
=== Resolvendo Códigos C# com Copilot ===

Escolha qual desafio deseja executar:
1 - Concatenar Dados
2 - Repetir Texto
3 - Operações Matemáticas

Digite o número do desafio: 1

Bem-vindo ao programa de concatenação de dados!
Insira um valor de sua escolha: Hello
Insira outro valor: World
Hello World

Pressione qualquer tecla para sair...
```

## 📁 Estrutura do Projeto

```
resolvendo-codigos-c-copilot-main/
│
├── Program.cs                  # Programa principal com menu de seleção
├── ConcatenarDados.cs         # Desafio 1: Concatenação de strings
├── RepetirTexto.cs            # Desafio 2: Repetição de textos
├── OperacoesMatematicas.cs    # Desafio 3: Operações matemáticas
├── ResolvendoCodigos.csproj   # Arquivo de projeto .NET
├── ResolvendoCodigos.sln      # Arquivo de solução Visual Studio
└── README.md                  # Documentação do projeto
```

## 🎓 Aprendizado

Este projeto demonstra conceitos fundamentais de programação em C#:

- **Entrada e Saída**: uso de `Console.ReadLine()` e `Console.WriteLine()`
- **Manipulação de Strings**: concatenação e repetição
- **Conversão de Tipos**: `int.Parse()`, `double.Parse()`
- **Estruturas de Controle**: `switch`, `for`
- **Boas Práticas**: uso de constantes, código organizado e modular
- **Tratamento Seguro**: operador null-coalescing para evitar exceções

## 👨‍💻 Autor

Gleriston Castro - Projeto desenvolvido como parte do desafio de código da Digital Innovation One (DIO).

## 📝 Licença

Este projeto é de código aberto e está disponível para fins educacionais.
