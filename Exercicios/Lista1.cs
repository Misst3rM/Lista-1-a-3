using System;

namespace ListaExercicios01
{
    class Program
    {
        static void Main(string[] args)
        {
            Exercicio01();
            Exercicio02();
            Exercicio03();
            Exercicio04();
            Exercicio05();
            Exercicio06();
            Exercicio07();
            Exercicio08();
            Exercicio09();
            Exercicio10();
            Exercicio11();
            Exercicio12();
            Exercicio13();
            Exercicio14();
            Exercicio15();
            Exercicio16();
            Exercicio17();
            Exercicio18();
            Exercicio19();
            Exercicio20();
            Exercicio21();
            Exercicio22();
            Exercicio23();
            Exercicio24();
            Exercicio25();
            Exercicio26();
            Exercicio27();
            Exercicio28();
            Exercicio29();
            Exercicio30();
            Exercicio31();
            Exercicio32();
            Exercicio33();
            Exercicio34();
            Exercicio35();
            Exercicio36();
            Exercicio37();
            Exercicio38();
            Exercicio39();
            Exercicio40();
            Exercicio41();
            Exercicio42();
            Exercicio43();
            Exercicio44();
            Exercicio45();
            Exercicio46();
            Exercicio47();
            Exercicio48();
            Exercicio49();
            Exercicio50();
            Exercicio51();
            Exercicio52();
            Exercicio53();
            Exercicio54();
            Exercicio55();
            Exercicio56();
            Exercicio57();
            Exercicio58();
            Exercicio59();
            Exercicio60();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        
        static void Exercicio01()
        {
            Console.WriteLine("=== Exercício 01 ===");
            Console.WriteLine("Meu primeiro programa em C#.");
            Console.WriteLine();
        }

        
        static void Exercicio02()
        {
            Console.WriteLine("=== Exercício 02 ===");
            Console.WriteLine("Nome: Murilo Manoel");
            Console.WriteLine("Idade: 24");
            Console.WriteLine("Curso: Análise e Desenvolvimento de Sistemas");
            Console.WriteLine();
        }

        
        static void Exercicio03()
        {
            Console.WriteLine("=== Exercício 03 ===");
            string mensagem = "Olá, isto e uma mensagem";
            Console.WriteLine(mensagem);
            Console.WriteLine();
        }

        
        static void Exercicio04()
        {
            Console.WriteLine("=== Exercício 04 ===");
            int anoAtual = 2026;
            Console.WriteLine($"Estamos no ano {anoAtual}");
            Console.WriteLine();
        }

        
        static void Exercicio05()
        {
            Console.WriteLine("=== Exercício 05 ===");
            Console.WriteLine("Olá");
            Console.WriteLine("Tudo bem?");
            Console.WriteLine("Como você está?");
            Console.WriteLine();
        }

        
        static void Exercicio06()
        {
            Console.WriteLine("=== Exercício 06 ===");
            int idade = 25;
            double altura = 1.75;
            double peso = 70.5;
            decimal salario = 3500.00m;

            Console.WriteLine($"Idade: {idade}");
            Console.WriteLine($"Altura: {altura}");
            Console.WriteLine($"Peso: {peso}");
            Console.WriteLine($"Salário: {salario}");
            Console.WriteLine();
        }

        
        static void Exercicio07()
        {
            Console.WriteLine("=== Exercício 07 ===");
            int a = 10;
            int b = 3;

            Console.WriteLine($"Soma: {a + b}");
            Console.WriteLine($"Subtração: {a - b}");
            Console.WriteLine($"Multiplicação: {a * b}");
            Console.WriteLine($"Divisão: {a / b}");
            Console.WriteLine();
        }

        
        static void Exercicio08()
        {
            Console.WriteLine("=== Exercício 08 ===");
            decimal valor = 199.99m;
            Console.WriteLine(valor.ToString("C2", new System.Globalization.CultureInfo("pt-BR")));
            Console.WriteLine();
        }

        
        static void Exercicio09()
        {
            Console.WriteLine("=== Exercício 09 ===");
            long populacaoBrasil = 215000000;
            Console.WriteLine($"População do Brasil: {populacaoBrasil}");
            Console.WriteLine();
        }

        
        static void Exercicio10()
        {
            Console.WriteLine("=== Exercício 10 ===");
            byte nivel = 10;
            Console.WriteLine($"Nível: {nivel}");
            Console.WriteLine();
        }

        
        static void Exercicio11()
        {
            Console.WriteLine("=== Exercício 11 ===");
            float temperatura = 36.5f;
            Console.WriteLine($"Temperatura: {temperatura}");
            Console.WriteLine();
        }

        
        static void Exercicio12()
        {
            Console.WriteLine("=== Exercício 12 ===");
            int numero = 7;
            Console.WriteLine($"Dobro: {numero * 2}");
            Console.WriteLine($"Triplo: {numero * 3}");
            Console.WriteLine();
        }

        
        static void Exercicio13()
        {
            Console.WriteLine("=== Exercício 13 ===");
            string nome = "Maria";
            Console.WriteLine($"Olá, {nome}!");
            Console.WriteLine();
        }

        
        static void Exercicio14()
        {
            Console.WriteLine("=== Exercício 14 ===");
            string nome = "Maria";
            string sobrenome = "Souza";
            string nomeCompleto = nome + " " + sobrenome;
            Console.WriteLine(nomeCompleto);
            Console.WriteLine();
        }

        
        static void Exercicio15()
        {
            Console.WriteLine("=== Exercício 15 ===");
            string texto = "Programação em C#";
            Console.WriteLine($"Tamanho: {texto.Length}");
            Console.WriteLine();
        }

        
        static void Exercicio16()
        {
            Console.WriteLine("=== Exercício 16 ===");
            string texto = "Texto de Exemplo";
            Console.WriteLine($"Maiúsculo: {texto.ToUpper()}");
            Console.WriteLine($"Minúsculo: {texto.ToLower()}");
            Console.WriteLine();
        }

        
        static void Exercicio17()
        {
            Console.WriteLine("=== Exercício 17 ===");
            char inicial = 'M';
            Console.WriteLine($"Inicial: {inicial}");
            Console.WriteLine();
        }

        
        static void Exercicio18()
        {
            Console.WriteLine("=== Exercício 18 ===");
            string frase = "Eu gosto de Java";
            string novaFrase = frase.Replace("Java", "C#");
            Console.WriteLine(novaFrase);
            Console.WriteLine();
        }

        
        static void Exercicio19()
        {
            Console.WriteLine("=== Exercício 19 ===");
            int idade = 20;
            bool maiorDeIdade = idade >= 18;
            Console.WriteLine($"Maior de idade: {maiorDeIdade}");
            Console.WriteLine();
        }

        
        static void Exercicio20()
        {
            Console.WriteLine("=== Exercício 20 ===");
            bool temCartao = true;
            bool saldoSuficiente = true;
            bool podeComprar = temCartao && saldoSuficiente;
            Console.WriteLine($"Pode comprar: {podeComprar}");
            Console.WriteLine();
        }

        
        static void Exercicio21()
        {
            Console.WriteLine("=== Exercício 21 ===");
            bool estaLogado = false;
            Console.WriteLine($"Invertido: {!estaLogado}");
            Console.WriteLine();
        }

        
        static void Exercicio22()
        {
            Console.WriteLine("=== Exercício 22 ===");
            int x = 5;
            int y = 8;
            Console.WriteLine($"x == y: {x == y}");
            Console.WriteLine($"x != y: {x != y}");
            Console.WriteLine($"x > y: {x > y}");
            Console.WriteLine($"x < y: {x < y}");
            Console.WriteLine();
        }

        
        static void Exercicio23()
        {
            Console.WriteLine("=== Exercício 23 ===");
            int numeroInt = 100;
            long numeroLong = numeroInt;
            float numeroFloat = 10.5f;
            double numeroDouble = numeroFloat;

            Console.WriteLine($"int -> long: {numeroLong}");
            Console.WriteLine($"float -> double: {numeroDouble}");
            Console.WriteLine();
        }

        
        static void Exercicio24()
        {
            Console.WriteLine("=== Exercício 24 ===");
            double valorDouble = 9.78;
            int valorInt = (int)valorDouble;
            Console.WriteLine($"double: {valorDouble} -> int: {valorInt}");
            Console.WriteLine();
        }

        
        static void Exercicio25()
        {
            Console.WriteLine("=== Exercício 25 ===");
            long numeroLong = 1000;
            int numeroInt = (int)numeroLong;
            Console.WriteLine($"long: {numeroLong} -> int: {numeroInt}");
            Console.WriteLine();
        }

        
        static void Exercicio26()
        {
            Console.WriteLine("=== Exercício 26 ===");
            decimal valorDecimal = 15.75m;
            float valorFloat = (float)valorDecimal;
            Console.WriteLine($"decimal: {valorDecimal} -> float: {valorFloat}");
            Console.WriteLine();
        }

        
        static void Exercicio27()
        {
            Console.WriteLine("=== Exercício 27 ===");
            string texto = "100";
            int valorConvert = Convert.ToInt32(texto);
            int valorParse = int.Parse(texto);
            Console.WriteLine($"Convert: {valorConvert} | Parse: {valorParse}");
            Console.WriteLine();
        }

        
        static void Exercicio28()
        {
            Console.WriteLine("=== Exercício 28 ===");
            string texto = "250";
            bool sucesso = int.TryParse(texto, out int valor);
            Console.WriteLine($"Sucesso: {sucesso} | Valor: {valor}");
            Console.WriteLine();
        }

        
        static void Exercicio29()
        {
            Console.WriteLine("=== Exercício 29 ===");
            string texto = "abc";
            bool sucesso = int.TryParse(texto, out int valor);
            if (sucesso)
                Console.WriteLine($"Conversão bem-sucedida: {valor}");
            else
                Console.WriteLine("Não foi possível converter 'abc' para número.");
            Console.WriteLine();
        }

        
        static void Exercicio30()
        {
            Console.WriteLine("=== Exercício 30 ===");
            string texto = "500.75";
            double valorDouble = double.Parse(texto, System.Globalization.CultureInfo.InvariantCulture);
            int valorInt = (int)valorDouble;
            Console.WriteLine($"string -> double: {valorDouble} -> int: {valorInt}");
            Console.WriteLine();
        }

        
        static void Exercicio31()
        {
            Console.WriteLine("=== Exercício 31 ===");
            int n1 = 7, n2 = 8, n3 = 9;
            double media = (n1 + n2 + n3) / 3.0;
            Console.WriteLine($"Média: {media}");
            Console.WriteLine();
        }

        
        static void Exercicio32()
        {
            Console.WriteLine("=== Exercício 32 ===");
            decimal precoOriginal = 100.00m;
            decimal desconto = 0.15m;
            decimal valorFinal = precoOriginal - (precoOriginal * desconto);
            Console.WriteLine($"Valor final com desconto: {valorFinal}");
            Console.WriteLine();
        }

        
        static void Exercicio33()
        {
            Console.WriteLine("=== Exercício 33 ===");
            double baseRetangulo = 5.0;
            double altura = 3.0;
            double area = baseRetangulo * altura;
            Console.WriteLine($"Área do retângulo: {area}");
            Console.WriteLine();
        }

        
        static void Exercicio34()
        {
            Console.WriteLine("=== Exercício 34 ===");
            double distancia = 150.0;
            double tempo = 2.0;
            double velocidadeMedia = distancia / tempo;
            Console.WriteLine($"Velocidade média: {velocidadeMedia} km/h");
            Console.WriteLine();
        }

        
        static void Exercicio35()
        {
            Console.WriteLine("=== Exercício 35 ===");
            char letra = 'A';
            bool ehIgualA = letra == 'A';
            Console.WriteLine($"É igual a 'A': {ehIgualA}");
            Console.WriteLine();
        }

        
        static void Exercicio36()
        {
            Console.WriteLine("=== Exercício 36 ===");
            string texto = "Programação";
            string primeiros3 = texto.Substring(0, 3);
            Console.WriteLine($"Primeiros 3 caracteres: {primeiros3}");
            Console.WriteLine();
        }

        
        static void Exercicio37()
        {
            Console.WriteLine("=== Exercício 37 ===");
            string texto = "   texto com espaços   ";
            string textoLimpo = texto.Trim();
            Console.WriteLine($"Antes: '{texto}'");
            Console.WriteLine($"Depois: '{textoLimpo}'");
            Console.WriteLine();
        }

        
        static void Exercicio38()
        {
            Console.WriteLine("=== Exercício 38 ===");
            int numero = -15;
            bool ehPositivo = numero >= 0;
            Console.WriteLine(ehPositivo ? "O número é positivo." : "O número é negativo.");
            Console.WriteLine();
        }

        
        static void Exercicio39()
        {
            Console.WriteLine("=== Exercício 39 ===");
            int numero = 8;
            bool ehPar = numero % 2 == 0;
            Console.WriteLine($"O número {numero} é par: {ehPar}");
            Console.WriteLine();
        }

        
        static void Exercicio40()
        {
            Console.WriteLine("=== Exercício 40 ===");
            string texto1 = "csharp";
            string texto2 = "csharp";
            bool saoIguais = texto1.Equals(texto2);
            Console.WriteLine($"As strings são iguais: {saoIguais}");
            Console.WriteLine();
        }

        
        static void Exercicio41()
        {
            Console.WriteLine("=== Exercício 41 ===");
            double valor = 7.8567;
            double arredondado = Math.Round(valor, 2);
            Console.WriteLine($"Valor original: {valor} | Arredondado: {arredondado}");
            Console.WriteLine();
        }

        
        static void Exercicio42()
        {
            Console.WriteLine("=== Exercício 42 ===");
            int numero = 42;
            string texto = numero.ToString();
            Console.WriteLine($"Número convertido para texto: '{texto}'");
            Console.WriteLine();
        }

        
        static void Exercicio43()
        {
            Console.WriteLine("=== Exercício 43 ===");
            string texto = "123.45";
            double valor = Convert.ToDouble(texto, System.Globalization.CultureInfo.InvariantCulture);
            Console.WriteLine($"Valor convertido: {valor}");
            Console.WriteLine();
        }

        
        static void Exercicio44()
        {
            Console.WriteLine("=== Exercício 44 ===");
            string entrada = "1000";
            bool valido = int.TryParse(entrada, out int valor);
            Console.WriteLine($"Entrada válida: {valido} | Valor: {valor}");
            Console.WriteLine();
        }

        
        static void Exercicio45()
        {
            Console.WriteLine("=== Exercício 45 ===");
            string entrada = "dez";
            bool valido = int.TryParse(entrada, out int valor);
            Console.WriteLine($"Entrada válida: {valido}");
            if (!valido)
                Console.WriteLine("A entrada 'dez' não é um número válido.");
            Console.WriteLine();
        }

        
        static void Exercicio46()
        {
            Console.WriteLine("=== Exercício 46 ===");
            decimal salario = 2000.00m;
            decimal salarioComAumento = salario * 1.10m;
            Console.WriteLine($"Salário com 10% de aumento: {salarioComAumento}");
            Console.WriteLine();
        }

        
        static void Exercicio47()
        {
            Console.WriteLine("=== Exercício 47 ===");
            float altura = 1.80f;
            double alturaDouble = altura;
            Console.WriteLine($"Altura (double): {alturaDouble}");
            Console.WriteLine();
        }

        
        static void Exercicio48()
        {
            Console.WriteLine("=== Exercício 48 ===");
            long numeroGrande = 9999999999;
            int numeroConvertido = unchecked((int)numeroGrande);
            Console.WriteLine($"long: {numeroGrande} -> int: {numeroConvertido} (houve overflow/perda de dados)");
            Console.WriteLine();
        }

        
        static void Exercicio49()
        {
            Console.WriteLine("=== Exercício 49 ===");
            string frase = "Aprender C# é muito interessante";
            bool contemPalavra = frase.Contains("C#");
            Console.WriteLine($"A frase contém 'C#': {contemPalavra}");
            Console.WriteLine();
        }

        
        static void Exercicio50()
        {
            Console.WriteLine("=== Exercício 50 ===");
            string frase = "programacao em csharp";
            string novaFrase = frase.Replace("a", "@");
            Console.WriteLine(novaFrase);
            Console.WriteLine();
        }

        
        static void Exercicio51()
        {
            Console.WriteLine("=== Exercício 51 ===");
            bool ativo = true;
            Console.WriteLine($"Valor invertido: {!ativo}");
            Console.WriteLine();
        }

        
        static void Exercicio52()
        {
            Console.WriteLine("=== Exercício 52 ===");
            int num1 = 12;
            int num2 = 20;
            bool num1EhMaior = num1 > num2;
            Console.WriteLine(num1EhMaior ? $"{num1} é maior que {num2}" : $"{num2} é maior ou igual a {num1}");
            Console.WriteLine();
        }

        
        static void Exercicio53()
        {
            Console.WriteLine("=== Exercício 53 ===");
            string textoVazio = "";
            Console.WriteLine($"Tamanho da string vazia: {textoVazio.Length}");
            Console.WriteLine();
        }

        
        static void Exercicio54()
        {
            Console.WriteLine("=== Exercício 54 ===");
            decimal valor = 12.75m;
            int valorArredondado = (int)Math.Round(valor);
            Console.WriteLine($"Valor: {valor} -> Arredondado e convertido: {valorArredondado}");
            Console.WriteLine();
        }

        
        static void Exercicio55()
        {
            Console.WriteLine("=== Exercício 55 ===");
            double numero = 81;
            double raiz = Math.Sqrt(numero);
            Console.WriteLine($"Raiz quadrada de {numero}: {raiz}");
            Console.WriteLine();
        }

        
        static void Exercicio56()
        {
            Console.WriteLine("=== Exercício 56 ===");
            string texto1 = "15";
            string texto2 = "25";
            int soma = int.Parse(texto1) + int.Parse(texto2);
            Console.WriteLine($"Soma dos valores convertidos: {soma}");
            Console.WriteLine();
        }

        
        static void Exercicio57()
        {
            Console.WriteLine("=== Exercício 57 ===");
            Console.WriteLine("Um byte aceita valores de 0 a 255.");
            Console.WriteLine("Tentar atribuir 'byte valor = 300;' gera erro de compilação (overflow).");
            Console.WriteLine();
        }

        
        static void Exercicio58()
        {
            Console.WriteLine("=== Exercício 58 ===");
            int numeroInt = 500;
            long numeroLong = numeroInt;
            Console.WriteLine($"int: {numeroInt} -> long: {numeroLong}");
            Console.WriteLine();
        }

        
        static void Exercicio59()
        {
            Console.WriteLine("=== Exercício 59 ===");
            double numeroDouble = 99.999;
            float numeroFloat = (float)numeroDouble;
            Console.WriteLine($"double: {numeroDouble} -> float: {numeroFloat}");
            Console.WriteLine();
        }

        
        static void Exercicio60()
        {
            Console.WriteLine("=== Exercício 60 ===");
            string nome = "Carlos";
            int idade = 30;
            decimal salario = 4200.50m;
            Console.WriteLine($"Nome: {nome} | Idade: {idade} anos | Salário: {salario:C2}");
            Console.WriteLine();
        }
    }
}
