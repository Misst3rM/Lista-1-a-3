using System;
using System.Collections.Generic;
using System.Linq;

namespace ListaExercicios02
{
    // Classe usada no exercício 40 (lista de objetos Produto)
    class Produto
    {
        public string Nome { get; set; }
        public decimal Preco { get; set; }
    }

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
            int numero = -7;

            if (numero > 0)
                Console.WriteLine("O número é positivo.");
            else if (numero < 0)
                Console.WriteLine("O número é negativo.");
            else
                Console.WriteLine("O número é zero.");
            Console.WriteLine();
        }

        
        static void Exercicio02()
        {
            Console.WriteLine("=== Exercício 02 ===");
            int idade = 16;

            if (idade >= 18)
                Console.WriteLine("Maior de idade.");
            else
                Console.WriteLine("Menor de idade.");
            Console.WriteLine();
        }

        
        static void Exercicio03()
        {
            Console.WriteLine("=== Exercício 03 ===");
            int numero = 15;

            if (numero % 2 == 0)
                Console.WriteLine($"{numero} é par.");
            else
                Console.WriteLine($"{numero} é ímpar.");
            Console.WriteLine();
        }

        
        static void Exercicio04()
        {
            Console.WriteLine("=== Exercício 04 ===");
            int a = 12, b = 45, c = 30;
            int maior = a;

            if (b > maior) maior = b;
            if (c > maior) maior = c;

            Console.WriteLine($"O maior número é: {maior}");
            Console.WriteLine();
        }

        
        static void Exercicio05()
        {
            Console.WriteLine("=== Exercício 05 ===");
            double nota1 = 7.5;
            double nota2 = 6.0;
            double media = (nota1 + nota2) / 2;

            Console.WriteLine($"Média: {media}");
            Console.WriteLine(media >= 7 ? "Aprovado." : "Reprovado.");
            Console.WriteLine();
        }

        
        static void Exercicio06()
        {
            Console.WriteLine("=== Exercício 06 ===");
            int ano = 2024;
            bool bissexto = (ano % 4 == 0 && ano % 100 != 0) || (ano % 400 == 0);

            Console.WriteLine($"{ano} é bissexto: {bissexto}");
            Console.WriteLine();
        }

        
        static void Exercicio07()
        {
            Console.WriteLine("=== Exercício 07 ===");
            int numero = 35;

            if (numero >= 10 && numero <= 50)
                Console.WriteLine($"{numero} está entre 10 e 50.");
            else
                Console.WriteLine($"{numero} está fora do intervalo de 10 a 50.");
            Console.WriteLine();
        }

        
        static void Exercicio08()
        {
            Console.WriteLine("=== Exercício 08 ===");
            double peso = 70;
            double altura = 1.75;
            double imc = peso / (altura * altura);

            string classificacao;
            if (imc < 18.5)
                classificacao = "Abaixo do peso";
            else if (imc < 25)
                classificacao = "Peso normal";
            else if (imc < 30)
                classificacao = "Sobrepeso";
            else
                classificacao = "Obesidade";

            Console.WriteLine($"IMC: {imc:F2} - Classificação: {classificacao}");
            Console.WriteLine();
        }

        
        static void Exercicio09()
        {
            Console.WriteLine("=== Exercício 09 ===");
            string senha = "1234";

            if (senha == "1234")
                Console.WriteLine("Senha correta.");
            else
                Console.WriteLine("Senha incorreta.");
            Console.WriteLine();
        }

        
        static void Exercicio10()
        {
            Console.WriteLine("=== Exercício 10 ===");
            int opcao = 2;

            switch (opcao)
            {
                case 1:
                    Console.WriteLine("Você escolheu: Cadastrar");
                    break;
                case 2:
                    Console.WriteLine("Você escolheu: Editar");
                    break;
                case 3:
                    Console.WriteLine("Você escolheu: Excluir");
                    break;
                case 4:
                    Console.WriteLine("Você escolheu: Sair");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
            Console.WriteLine();
        }

        
        static void Exercicio11()
        {
            Console.WriteLine("=== Exercício 11 ===");
            int dia = 3;
            string nomeDia;

            switch (dia)
            {
                case 1: nomeDia = "Domingo"; break;
                case 2: nomeDia = "Segunda-feira"; break;
                case 3: nomeDia = "Terça-feira"; break;
                case 4: nomeDia = "Quarta-feira"; break;
                case 5: nomeDia = "Quinta-feira"; break;
                case 6: nomeDia = "Sexta-feira"; break;
                case 7: nomeDia = "Sábado"; break;
                default: nomeDia = "Dia inválido"; break;
            }

            Console.WriteLine($"Dia {dia} = {nomeDia}");
            Console.WriteLine();
        }

        
        static void Exercicio12()
        {
            Console.WriteLine("=== Exercício 12 ===");
            int nota = 85;
            int faixa = nota / 10;
            string conceito;

            switch (faixa)
            {
                case 10:
                case 9:
                    conceito = "A";
                    break;
                case 8:
                    conceito = "B";
                    break;
                case 7:
                    conceito = "C";
                    break;
                case 6:
                    conceito = "D";
                    break;
                default:
                    conceito = "F";
                    break;
            }

            Console.WriteLine($"Nota {nota} = Conceito {conceito}");
            Console.WriteLine();
        }

        
        static void Exercicio13()
        {
            Console.WriteLine("=== Exercício 13 ===");
            double ladoA = 3, ladoB = 4, ladoC = 5;

            bool formaTriangulo = (ladoA + ladoB > ladoC) &&
                                   (ladoA + ladoC > ladoB) &&
                                   (ladoB + ladoC > ladoA);

            Console.WriteLine($"Os lados formam um triângulo: {formaTriangulo}");
            Console.WriteLine();
        }

        
        static void Exercicio14()
        {
            Console.WriteLine("=== Exercício 14 ===");
            double ladoA = 5, ladoB = 5, ladoC = 5;
            string tipo;

            if (ladoA == ladoB && ladoB == ladoC)
                tipo = "Equilátero";
            else if (ladoA == ladoB || ladoA == ladoC || ladoB == ladoC)
                tipo = "Isósceles";
            else
                tipo = "Escaleno";

            Console.WriteLine($"Tipo de triângulo: {tipo}");
            Console.WriteLine();
        }

        
        static void Exercicio15()
        {
            Console.WriteLine("=== Exercício 15 ===");
            double numero1 = 10;
            double numero2 = 3;
            char operador = '+';
            double resultado;

            switch (operador)
            {
                case '+':
                    resultado = numero1 + numero2;
                    break;
                case '-':
                    resultado = numero1 - numero2;
                    break;
                case '*':
                    resultado = numero1 * numero2;
                    break;
                case '/':
                    resultado = numero1 / numero2;
                    break;
                default:
                    resultado = 0;
                    Console.WriteLine("Operador inválido.");
                    break;
            }

            Console.WriteLine($"{numero1} {operador} {numero2} = {resultado}");
            Console.WriteLine();
        }

        
        static void Exercicio16()
        {
            Console.WriteLine("=== Exercício 16 ===");
            for (int i = 1; i <= 100; i++)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
        }

        
        static void Exercicio17()
        {
            Console.WriteLine("=== Exercício 17 ===");
            for (int i = 1; i <= 50; i++)
            {
                if (i % 2 == 0)
                    Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
        }

        
        static void Exercicio18()
        {
            Console.WriteLine("=== Exercício 18 ===");
            int n = 10;
            int soma = 0;

            for (int i = 1; i <= n; i++)
            {
                soma += i;
            }

            Console.WriteLine($"Soma de 1 a {n}: {soma}");
            Console.WriteLine();
        }

        
        static void Exercicio19()
        {
            Console.WriteLine("=== Exercício 19 ===");
            int numero = 5;
            long fatorial = 1;

            for (int i = 1; i <= numero; i++)
            {
                fatorial *= i;
            }

            Console.WriteLine($"Fatorial de {numero}: {fatorial}");
            Console.WriteLine();
        }

        
        static void Exercicio20()
        {
            Console.WriteLine("=== Exercício 20 ===");
            int numero = 7;

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{numero} x {i} = {numero * i}");
            }
            Console.WriteLine();
        }

        
        static void Exercicio21()
        {
            Console.WriteLine("=== Exercício 21 ===");
            for (int i = 10; i >= 0; i--)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
        }

        
        static void Exercicio22()
        {
            Console.WriteLine("=== Exercício 22 ===");
            
            int[] entradas = { 5, 8, 12, 3, 0 };
            int indice = 0;

            Console.WriteLine("Números digitados até o 0:");
            while (entradas[indice] != 0)
            {
                Console.WriteLine(entradas[indice]);
                indice++;
            }
            Console.WriteLine("Digite 0 para parar. (0 detectado, encerrando)");
            Console.WriteLine();
        }

        
        static void Exercicio23()
        {
            Console.WriteLine("=== Exercício 23 ===");
            int[] numeros = { 10, 20, 30, 40, 50 };
            double soma = 0;

            foreach (int numero in numeros)
            {
                soma += numero;
            }

            double media = soma / numeros.Length;
            Console.WriteLine($"Média: {media}");
            Console.WriteLine();
        }

        
        static void Exercicio24()
        {
            Console.WriteLine("=== Exercício 24 ===");
            int[] numeros = { -5, 10, 3, -1, 8, 0, 15 };
            int contadorPositivos = 0;

            foreach (int numero in numeros)
            {
                if (numero > 0)
                    contadorPositivos++;
            }

            Console.WriteLine($"Quantidade de números positivos: {contadorPositivos}");
            Console.WriteLine();
        }

        
        static void Exercicio25()
        {
            Console.WriteLine("=== Exercício 25 ===");
            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 != 0)
                    Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
        }

        
        static void Exercicio26()
        {
            Console.WriteLine("=== Exercício 26 ===");
            List<string> nomes = new List<string> { "Ana", "Bruno", "Carla", "Diego" };

            foreach (string nome in nomes)
            {
                Console.WriteLine(nome);
            }
            Console.WriteLine();
        }

        
        static void Exercicio27()
        {
            Console.WriteLine("=== Exercício 27 ===");
            List<int> numeros = new List<int> { 5, 10, 15, 20 };
            int soma = 0;

            foreach (int numero in numeros)
            {
                soma += numero;
            }

            Console.WriteLine($"Soma dos elementos: {soma}");
            Console.WriteLine();
        }

        
        static void Exercicio28()
        {
            Console.WriteLine("=== Exercício 28 ===");
            List<string> palavras = new List<string> { "casa", "computador", "sol", "programação", "café" };
            int contador = 0;

            foreach (string palavra in palavras)
            {
                if (palavra.Length > 5)
                    contador++;
            }

            Console.WriteLine($"Palavras com mais de 5 letras: {contador}");
            Console.WriteLine();
        }

        
        static void Exercicio29()
        {
            Console.WriteLine("=== Exercício 29 ===");
            List<int> numeros = new List<int> { 12, 45, 7, 89, 34 };
            int maior = numeros[0];

            foreach (int numero in numeros)
            {
                if (numero > maior)
                    maior = numero;
            }

            Console.WriteLine($"Maior número: {maior}");
            Console.WriteLine();
        }

        
        static void Exercicio30()
        {
            Console.WriteLine("=== Exercício 30 ===");
            List<int> numeros = new List<int> { 1, 2, 3, 4, 5 };
            List<int> invertida = new List<int>();

            for (int i = numeros.Count - 1; i >= 0; i--)
            {
                invertida.Add(numeros[i]);
            }

            Console.WriteLine("Lista invertida: " + string.Join(", ", invertida));
            Console.WriteLine();
        }

        
        static void Exercicio31()
        {
            Console.WriteLine("=== Exercício 31 ===");
            List<int> numeros = new List<int>();
            numeros.Add(10);
            numeros.Add(20);
            numeros.Add(30);
            numeros.Add(40);
            numeros.Add(50);

            Console.WriteLine("Lista: " + string.Join(", ", numeros));
            Console.WriteLine();
        }

        
        static void Exercicio32()
        {
            Console.WriteLine("=== Exercício 32 ===");
            List<int> numeros = new List<int> { 10, 20, 30, 40, 50 };
            numeros.Remove(30);

            Console.WriteLine("Lista após remover o 30: " + string.Join(", ", numeros));
            Console.WriteLine();
        }

        
        static void Exercicio33()
        {
            Console.WriteLine("=== Exercício 33 ===");
            List<int> numeros = new List<int> { 10, 20, 30, 40, 50 };
            int numeroProcurado = 30;

            bool contem = numeros.Contains(numeroProcurado);
            Console.WriteLine($"A lista contém o número {numeroProcurado}: {contem}");
            Console.WriteLine();
        }

        
        static void Exercicio34()
        {
            Console.WriteLine("=== Exercício 34 ===");
            List<int> numeros = new List<int> { 40, 10, 30, 20, 50 };
            numeros.Sort();

            Console.WriteLine("Lista ordenada (crescente): " + string.Join(", ", numeros));
            Console.WriteLine();
        }

        
        static void Exercicio35()
        {
            Console.WriteLine("=== Exercício 35 ===");
            List<int> numeros = new List<int> { 40, 10, 30, 20, 50 };
            numeros.Sort();
            numeros.Reverse();

            Console.WriteLine("Lista ordenada (decrescente): " + string.Join(", ", numeros));
            Console.WriteLine();
        }

        
        static void Exercicio36()
        {
            Console.WriteLine("=== Exercício 36 ===");
            Dictionary<string, double> alunos = new Dictionary<string, double>
            {
                { "Ana", 8.5 },
                { "Bruno", 7.0 },
                { "Carla", 9.2 }
            };

            Console.WriteLine("Dictionary criado com " + alunos.Count + " alunos.");
            Console.WriteLine();
        }

        
        static void Exercicio37()
        {
            Console.WriteLine("=== Exercício 37 ===");
            Dictionary<string, double> alunos = new Dictionary<string, double>
            {
                { "Ana", 8.5 },
                { "Bruno", 7.0 },
                { "Carla", 9.2 }
            };

            string nomeBuscado = "Bruno";
            if (alunos.TryGetValue(nomeBuscado, out double nota))
                Console.WriteLine($"Nota de {nomeBuscado}: {nota}");
            else
                Console.WriteLine("Aluno não encontrado.");
            Console.WriteLine();
        }

        
        static void Exercicio38()
        {
            Console.WriteLine("=== Exercício 38 ===");
            Dictionary<string, double> alunos = new Dictionary<string, double>
            {
                { "Ana", 8.5 },
                { "Bruno", 7.0 },
                { "Carla", 9.2 }
            };

            foreach (KeyValuePair<string, double> par in alunos)
            {
                Console.WriteLine($"{par.Key}: {par.Value}");
            }
            Console.WriteLine();
        }

        
        static void Exercicio39()
        {
            Console.WriteLine("=== Exercício 39 ===");
            List<int> numeros = new List<int> { 10, 20, 30, 40, 50 };
            Console.WriteLine($"Quantidade de elementos: {numeros.Count}");
            Console.WriteLine();
        }

        
        static void Exercicio40()
        {
            Console.WriteLine("=== Exercício 40 ===");
            List<Produto> produtos = new List<Produto>
            {
                new Produto { Nome = "Notebook", Preco = 3500.00m },
                new Produto { Nome = "Mouse", Preco = 50.00m },
                new Produto { Nome = "Teclado", Preco = 120.00m }
            };

            foreach (Produto produto in produtos)
            {
                Console.WriteLine($"{produto.Nome} - R$ {produto.Preco}");
            }
            Console.WriteLine();
        }

        
        static int Somar(int a, int b)
        {
            return a + b;
        }

        static void Exercicio41()
        {
            Console.WriteLine("=== Exercício 41 ===");
            int resultado = Somar(15, 25);
            Console.WriteLine($"Soma: {resultado}");
            Console.WriteLine();
        }

        
        static int Maior(int a, int b)
        {
            return a > b ? a : b;
        }

        static void Exercicio42()
        {
            Console.WriteLine("=== Exercício 42 ===");
            int resultado = Maior(20, 35);
            Console.WriteLine($"Maior número: {resultado}");
            Console.WriteLine();
        }

        
        static double CalcularMedia(double n1, double n2, double n3)
        {
            return (n1 + n2 + n3) / 3;
        }

        static void Exercicio43()
        {
            Console.WriteLine("=== Exercício 43 ===");
            double media = CalcularMedia(7, 8, 9);
            Console.WriteLine($"Média: {media}");
            Console.WriteLine();
        }

        
        static bool EhPar(int numero)
        {
            return numero % 2 == 0;
        }

        static void Exercicio44()
        {
            Console.WriteLine("=== Exercício 44 ===");
            Console.WriteLine($"10 é par: {EhPar(10)}");
            Console.WriteLine();
        }

        
        static int SomarLista(List<int> numeros)
        {
            int soma = 0;
            foreach (int numero in numeros)
                soma += numero;
            return soma;
        }

        static void Exercicio45()
        {
            Console.WriteLine("=== Exercício 45 ===");
            List<int> numeros = new List<int> { 5, 10, 15 };
            Console.WriteLine($"Soma da lista: {SomarLista(numeros)}");
            Console.WriteLine();
        }

        
        static string InverterString(string texto)
        {
            char[] caracteres = texto.ToCharArray();
            Array.Reverse(caracteres);
            return new string(caracteres);
        }

        static void Exercicio46()
        {
            Console.WriteLine("=== Exercício 46 ===");
            string texto = "programação";
            Console.WriteLine($"Original: {texto}");
            Console.WriteLine($"Invertida: {InverterString(texto)}");
            Console.WriteLine();
        }

        
        static int CalcularIdade(int anoNascimento)
        {
            return DateTime.Now.Year - anoNascimento;
        }

        static void Exercicio47()
        {
            Console.WriteLine("=== Exercício 47 ===");
            int idade = CalcularIdade(2000);
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine();
        }

        
        static void DobrarValor(ref int numero)
        {
            numero *= 2;
        }

        static void Exercicio48()
        {
            Console.WriteLine("=== Exercício 48 ===");
            int valor = 10;
            Console.WriteLine($"Antes: {valor}");
            DobrarValor(ref valor);
            Console.WriteLine($"Depois: {valor}");
            Console.WriteLine();
        }

        
        static List<int> ObterPares(List<int> numeros)
        {
            List<int> pares = new List<int>();
            foreach (int numero in numeros)
            {
                if (numero % 2 == 0)
                    pares.Add(numero);
            }
            return pares;
        }

        static void Exercicio49()
        {
            Console.WriteLine("=== Exercício 49 ===");
            List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            List<int> pares = ObterPares(numeros);
            Console.WriteLine("Números pares: " + string.Join(", ", pares));
            Console.WriteLine();
        }

        
        static bool ValidarSenha(string senha)
        {
            return senha == "1234";
        }

        static void Exercicio50()
        {
            Console.WriteLine("=== Exercício 50 ===");
            Console.WriteLine($"Senha válida: {ValidarSenha("1234")}");
            Console.WriteLine();
        }

        
        static void Exercicio51()
        {
            Console.WriteLine("=== Exercício 51 ===");
            string texto = "programação em c#";
            Console.WriteLine(texto.ToUpper());
            Console.WriteLine();
        }

        
        static void Exercicio52()
        {
            Console.WriteLine("=== Exercício 52 ===");
            string frase = "Aprendendo C# na UniCV";
            Console.WriteLine($"Quantidade de caracteres: {frase.Length}");
            Console.WriteLine();
        }

        
        static void Exercicio53()
        {
            Console.WriteLine("=== Exercício 53 ===");
            string frase = "Estou estudando estruturas de repetição";
            bool contem = frase.Contains("repetição");
            Console.WriteLine($"A frase contém a palavra 'repetição': {contem}");
            Console.WriteLine();
        }

        
        static void Exercicio54()
        {
            Console.WriteLine("=== Exercício 54 ===");
            string frase = "Eu amo Java";
            string novaFrase = frase.Replace("Java", "C#");
            Console.WriteLine(novaFrase);
            Console.WriteLine();
        }

        
        static void Exercicio55()
        {
            Console.WriteLine("=== Exercício 55 ===");
            string texto = "Faculdade";
            string primeiros3 = texto.Substring(0, 3);
            Console.WriteLine($"Primeiros 3 caracteres: {primeiros3}");
            Console.WriteLine();
        }

        
        static void Exercicio56()
        {
            Console.WriteLine("=== Exercício 56 ===");
            DateTime hoje = DateTime.Now;
            Console.WriteLine($"Data atual: {hoje:dd/MM/yyyy}");
            Console.WriteLine();
        }

        
        static void Exercicio57()
        {
            Console.WriteLine("=== Exercício 57 ===");
            DateTime data1 = new DateTime(2026, 1, 1);
            DateTime data2 = new DateTime(2026, 8, 26);
            TimeSpan diferenca = data2 - data1;

            Console.WriteLine($"Diferença entre as datas: {diferenca.Days} dias");
            Console.WriteLine();
        }

        
        static void Exercicio58()
        {
            Console.WriteLine("=== Exercício 58 ===");
            DateTime hoje = DateTime.Now;
            DateTime dataFutura = hoje.AddDays(30);

            Console.WriteLine($"Data atual: {hoje:dd/MM/yyyy}");
            Console.WriteLine($"Data + 30 dias: {dataFutura:dd/MM/yyyy}");
            Console.WriteLine();
        }

        
        static void Exercicio59()
        {
            Console.WriteLine("=== Exercício 59 ===");
            DateTime data = DateTime.Now;
            bool fimDeSemana = data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday;

            Console.WriteLine($"Data: {data:dd/MM/yyyy} ({data.DayOfWeek})");
            Console.WriteLine($"É fim de semana: {fimDeSemana}");
            Console.WriteLine();
        }

        // 60. Dias restantes até o final do ano
        static void Exercicio60()
        {
            
            DateTime hoje = DateTime.Now;
            DateTime finalDoAno = new DateTime(hoje.Year, 12, 31);
            int diasRestantes = (finalDoAno - hoje).Days;

            Console.WriteLine($"Dias restantes até o final do ano: {diasRestantes}");
            Console.WriteLine();
        }
    }
}
