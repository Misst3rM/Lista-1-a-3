using System;
using System.Collections.Generic;

namespace ListaExercicios03
{
    // ======================================================================
    // BLOCO 1 – CLASSES E ENCAPSULAMENTO (1–30)
    // ======================================================================

    // Exercícios 1-5: classe Pessoa com Nome, Idade, método Apresentar(),
    // dois construtores (um só com Nome, outro com Nome e Idade) e validação
    // para não permitir idade negativa.
    class Pessoa
    {
        public string Nome { get; set; }
        private int _idade;
        public int Idade
        {
            get => _idade;
            set => _idade = value < 0 ? 0 : value; // Ex.5: valida idade negativa
        }

        // Ex.3: construtor que recebe apenas o nome
        public Pessoa(string nome)
        {
            Nome = nome;
            Idade = 0;
        }

        // Ex.4: construtor que recebe nome e idade
        public Pessoa(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }

        // Ex.2: método que exibe os dados
        public virtual void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome} | Idade: {Idade}");
        }
    }

    // Exercícios 6-8: classe Produto com Nome, Preço (não aceita <= 0)
    // e método AplicarDesconto(percentual).
    class Produto
    {
        public string Nome { get; set; }

        private decimal _preco;
        public decimal Preco
        {
            get => _preco;
            set => _preco = value <= 0 ? throw new ArgumentException("Preço deve ser maior que zero.") : value;
        }

        public Produto(string nome, decimal preco)
        {
            Nome = nome;
            Preco = preco;
        }

        public void AplicarDesconto(double percentual)
        {
            Preco -= Preco * (decimal)(percentual / 100);
        }
    }

    // Exercícios 9-11: ContaBancaria com saldo privado, Depositar, Sacar
    // (não permite sacar valor maior que o saldo).
    class ContaBancaria
    {
        private decimal saldo;

        public ContaBancaria(decimal saldoInicial = 0)
        {
            saldo = saldoInicial;
        }

        public void Depositar(decimal valor)
        {
            if (valor > 0) saldo += valor;
        }

        public void Sacar(decimal valor)
        {
            if (valor > saldo)
                Console.WriteLine("Saldo insuficiente.");
            else
                saldo -= valor;
        }

        public decimal ConsultarSaldo() => saldo;
    }

    // Exercícios 12-13: Aluno com Nota e método Aprovado() (bool).
    class Aluno
    {
        public double Nota { get; set; }
        public Aluno(double nota) { Nota = nota; }
        public bool Aprovado() => Nota >= 7;
    }

    // Ex.14: propriedade somente leitura (só tem get, definida no construtor)
    class Livro
    {
        public string Titulo { get; } // somente leitura
        public Livro(string titulo) { Titulo = titulo; }
    }

    // Ex.15: propriedade com private set (só a própria classe altera)
    class Pedido
    {
        public int Id { get; private set; }
        private static int proximoId = 1;

        // Ex.24: Id gerado automaticamente
        public Pedido()
        {
            Id = proximoId++;
        }
    }

    // Ex.16: classe com campo readonly
    class Configuracao
    {
        public readonly string NomeSistema; // só pode ser atribuído no construtor
        public Configuracao(string nome) { NomeSistema = nome; }
    }

    // Ex.17: constante PI
    class MatematicaUtil
    {
        public const double PI = 3.14159265359;

        // Ex.18: método estático Somar
        public static int Somar(int a, int b) => a + b;
    }

    // Ex.19: classe com contador estático de instâncias
    class Usuario
    {
        public static int TotalDeInstancias = 0;
        public Usuario()
        {
            TotalDeInstancias++;
        }
    }

    // Ex.20: sobrescreve ToString()
    class Ponto
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Ponto(int x, int y) { X = x; Y = y; }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }

    // Exercícios 21-22: Carro com método Acelerar, usando "this" no construtor
    class Carro
    {
        public string Modelo { get; set; }
        public int VelocidadeAtual { get; set; }

        public Carro(string modelo)
        {
            this.Modelo = modelo; // Ex.22: uso explícito de "this"
            this.VelocidadeAtual = 0;
        }

        public void Acelerar(int incremento)
        {
            VelocidadeAtual += incremento;
        }
    }

    // Ex.23: propriedade calculada (não armazena valor, calcula na hora)
    class Retangulo
    {
        public double Base { get; set; }
        public double Altura { get; set; }
        public double Area => Base * Altura; // propriedade calculada

        public Retangulo(double baseRet, double altura)
        {
            Base = baseRet;
            Altura = altura;
        }
    }

    // Ex.25: método com expressão lambda (expression-bodied member)
    class Calculadora
    {
        public int Dobro(int numero) => numero * 2; // corpo em expressão lambda
    }

    // Ex.26: método com parâmetro opcional
    class Saudacao
    {
        public string Cumprimentar(string nome, string saudacaoTexto = "Olá")
        {
            return $"{saudacaoTexto}, {nome}!";
        }
    }

    // Ex.27: classe com init-only property (C# 9+)
    class Endereco
    {
        public string Rua { get; init; }
        public string Cidade { get; init; }
    }

    // Ex.28: record Cliente
    record Cliente(string Nome, string Email);

    // Ex.29: classe com método que retorna string formatada
    class Nota
    {
        public double Valor { get; set; }
        public string ObterFormatada() => $"Nota: {Valor:F2}";
    }

    // Ex.30: encapsulamento completo em uma classe Funcionario
    class Funcionario
    {
        private string _nome;
        private decimal _salario;

        public string Nome
        {
            get => _nome;
            set => _nome = string.IsNullOrWhiteSpace(value) ? "Sem nome" : value;
        }

        public decimal Salario
        {
            get => _salario;
            set => _salario = value < 0 ? 0 : value;
        }

        public Funcionario(string nome, decimal salario)
        {
            Nome = nome;
            Salario = salario;
        }

        public void AumentarSalario(decimal percentual)
        {
            Salario += Salario * (percentual / 100);
        }
    }

    // ======================================================================
    // BLOCO 2 – HERANÇA (31–60)
    // ======================================================================

    // Ex.31 e 33: classe base Animal com método virtual EmitirSom()
    class Animal
    {
        public string Nome { get; set; }
        public Animal(string nome) { Nome = nome; }

        public virtual void EmitirSom()
        {
            Console.WriteLine($"{Nome} faz um som genérico.");
        }
    }

    // Ex.32 e 34: Cachorro herda Animal e sobrescreve EmitirSom()
    class Cachorro : Animal
    {
        public Cachorro(string nome) : base(nome) { }

        public override void EmitirSom()
        {
            Console.WriteLine($"{Nome} (cachorro) diz: Au au!");
        }
    }

    // Ex.35: classe Gato também herdando de Animal
    class Gato : Animal
    {
        public Gato(string nome) : base(nome) { }

        public override void EmitirSom()
        {
            Console.WriteLine($"{Nome} (gato) diz: Miau!");
        }
    }

    // Exercícios 37-42: Veiculo (base), Carro e Moto (derivadas),
    // uso de base() no construtor e método virtual CalcularConsumo sobrescrito.
    class Veiculo
    {
        public string Modelo { get; set; }
        public double Km { get; set; }

        public Veiculo(string modelo, double km)
        {
            Modelo = modelo;
            Km = km;
        }

        public virtual double CalcularConsumo()
        {
            return Km / 10; // consumo genérico: 10 km/l
        }
    }

    class CarroVeiculo : Veiculo
    {
        public CarroVeiculo(string modelo, double km) : base(modelo, km) { } // Ex.40: base()

        public override double CalcularConsumo()
        {
            return Km / 12; // carro: 12 km/l
        }
    }

    class Moto : Veiculo
    {
        public Moto(string modelo, double km) : base(modelo, km) { }

        public override double CalcularConsumo()
        {
            return Km / 25; // moto: 25 km/l
        }
    }

    // Ex.43: classe sealed (não pode ser herdada)
    sealed class Utilitario
    {
        public static string Versao => "1.0.0";
    }

    // Ex.44: sealed override (impede que outra classe sobrescreva de novo)
    class FormaBase
    {
        public virtual void Desenhar() => Console.WriteLine("Desenhando forma base.");
    }

    class FormaIntermediaria : FormaBase
    {
        public sealed override void Desenhar() => Console.WriteLine("Desenhando forma intermediária (sealed).");
        // Uma classe que herdar de FormaIntermediaria não pode mais sobrescrever Desenhar().
    }

    // Exercícios 45-48: herança em múltiplos níveis
    // Pessoa (já criada no Bloco 1) -> Funcionario2 -> Gerente
    class Funcionario2 : Pessoa
    {
        public decimal Salario { get; set; }

        public Funcionario2(string nome, int idade, decimal salario) : base(nome, idade)
        {
            Salario = salario;
        }
    }

    class Gerente : Funcionario2
    {
        public decimal Bonus { get; set; }

        public Gerente(string nome, int idade, decimal salario, decimal bonus)
            : base(nome, idade, salario)
        {
            Bonus = bonus;
        }
    }

    // Exercícios 49-52: uso de "protected", override parcial com base.Metodo()
    class ContaProtegida
    {
        protected decimal saldo; // Ex.49: campo protected, acessível pelas classes filhas

        public ContaProtegida(decimal saldoInicial)
        {
            saldo = saldoInicial;
        }

        public virtual void ExibirSaldo()
        {
            Console.WriteLine($"Saldo: {saldo}");
        }
    }

    class ContaEspecial : ContaProtegida
    {
        public ContaEspecial(decimal saldoInicial) : base(saldoInicial) { }

        public void AdicionarBonus(decimal bonus)
        {
            saldo += bonus; // Ex.50: acessando membro protected da classe base
        }

        public override void ExibirSaldo()
        {
            base.ExibirSaldo(); // Ex.52: chama a implementação da classe base
            Console.WriteLine("(Conta Especial com bônus aplicado)");
        }
    }

    // Exercícios 53-55: Conta (base) -> ContaCorrente e ContaPoupanca,
    // cada uma sobrescrevendo o método Sacar.
    class Conta
    {
        protected decimal saldo;
        public Conta(decimal saldoInicial) { saldo = saldoInicial; }

        public virtual void Sacar(decimal valor)
        {
            if (valor <= saldo)
                saldo -= valor;
            else
                Console.WriteLine("Saldo insuficiente.");
        }

        public decimal ConsultarSaldo() => saldo;
    }

    class ContaCorrente : Conta
    {
        public decimal LimiteChequeEspecial { get; set; }

        public ContaCorrente(decimal saldoInicial, decimal limite) : base(saldoInicial)
        {
            LimiteChequeEspecial = limite;
        }

        public override void Sacar(decimal valor)
        {
            if (valor <= saldo + LimiteChequeEspecial)
                saldo -= valor;
            else
                Console.WriteLine("Saldo e limite insuficientes.");
        }
    }

    class ContaPoupanca : Conta
    {
        public ContaPoupanca(decimal saldoInicial) : base(saldoInicial) { }

        public override void Sacar(decimal valor)
        {
            // Poupança: sem limite especial, apenas verifica saldo
            base.Sacar(valor);
        }
    }

    // Ex.56: hierarquia de 4 níveis
    class NivelA
    {
        public virtual void Exibir() => Console.WriteLine("Nível A");
    }
    class NivelB : NivelA
    {
        public override void Exibir() => Console.WriteLine("Nível B");
    }
    class NivelC : NivelB
    {
        public override void Exibir() => Console.WriteLine("Nível C");
    }
    class NivelD : NivelC
    {
        public override void Exibir() => Console.WriteLine("Nível D");
    }

    // ======================================================================
    // BLOCO 3 – CLASSE ABSTRATA (61–75)
    // ======================================================================

    // Exercícios 61-65: classe abstrata Forma com método abstrato CalcularArea(),
    // implementada por Quadrado e Circulo; polimorfismo com lista de Forma.
    abstract class Forma
    {
        public abstract double CalcularArea();
    }

    class Quadrado : Forma
    {
        public double Lado { get; set; }
        public Quadrado(double lado) { Lado = lado; }
        public override double CalcularArea() => Lado * Lado;
    }

    class Circulo : Forma
    {
        public double Raio { get; set; }
        public Circulo(double raio) { Raio = raio; }
        public override double CalcularArea() => Math.PI * Raio * Raio;
    }

    // Exercícios 66-67: propriedade abstrata implementada em classe concreta
    abstract class FormaComNome
    {
        public abstract string NomeForma { get; } // propriedade abstrata
    }

    class Triangulo : FormaComNome
    {
        public override string NomeForma => "Triângulo"; // Ex.67: implementação concreta
    }

    // Exercícios 68-74: classe abstrata Funcionario com CalcularSalario() abstrato,
    // construtor protegido e mistura de método abstrato + virtual.
    abstract class FuncionarioAbstrato
    {
        public string Nome { get; set; }

        // Ex.72 e 73: construtor na classe abstrata, com "protected"
        protected FuncionarioAbstrato(string nome)
        {
            Nome = nome;
        }

        public abstract decimal CalcularSalario(); // Ex.69: método abstrato

        // Ex.74: método virtual com implementação padrão (pode ser sobrescrito ou não)
        public virtual void ExibirDados()
        {
            Console.WriteLine($"{Nome} - Salário: {CalcularSalario():C2}");
        }
    }

    class Desenvolvedor : FuncionarioAbstrato
    {
        public Desenvolvedor(string nome) : base(nome) { }
        public override decimal CalcularSalario() => 6000m;
    }

    class GerenteAbstrato : FuncionarioAbstrato
    {
        public GerenteAbstrato(string nome) : base(nome) { }
        public override decimal CalcularSalario() => 9500m;
        // Não sobrescreve ExibirDados(), então usa a implementação virtual da base.
    }

    // Ex.75: classe abstrata que implementa uma interface
    interface IIdentificavel
    {
        int ObterId();
    }

    abstract class EntidadeBase : IIdentificavel
    {
        protected int id;
        protected EntidadeBase(int id) { this.id = id; }

        public int ObterId() => id; // implementa o método da interface

        public abstract string Descricao(); // continua abstrato
    }

    // Classe concreta usada para demonstrar o Ex.75 (EntidadeBase é abstrata)
    class Produto75 : EntidadeBase
    {
        private string descricao;
        public Produto75(int id, string descricao) : base(id) { this.descricao = descricao; }
        public override string Descricao() => descricao;
    }

    // ======================================================================
    // BLOCO 4 – INTERFACES E POLIMORFISMO (76–90)
    // ======================================================================

    // Exercícios 76-77: interface IImprimivel implementada por Documento
    interface IImprimivel
    {
        void Imprimir();
    }

    class Documento : IImprimivel
    {
        public string Conteudo { get; set; }
        public Documento(string conteudo) { Conteudo = conteudo; }
        public void Imprimir() => Console.WriteLine($"Imprimindo: {Conteudo}");
    }

    // Exercícios 78-80: interface IAutenticavel implementada por
    // Administrador e Cliente
    interface IAutenticavel
    {
        bool Autenticar(string senha);
    }

    class Administrador : IAutenticavel
    {
        private string senhaCorreta = "admin123";
        public bool Autenticar(string senha) => senha == senhaCorreta;
    }

    class ClienteAutenticavel : IAutenticavel
    {
        private string senhaCorreta = "cliente123";
        public bool Autenticar(string senha) => senha == senhaCorreta;
    }

    // Ex.81: classe implementando duas interfaces
    interface IPersistivel
    {
        void Salvar();
    }

    class Relatorio : IImprimivel, IPersistivel
    {
        public void Imprimir() => Console.WriteLine("Imprimindo relatório...");
        public void Salvar() => Console.WriteLine("Salvando relatório...");
    }

    // Ex.82: interface com propriedade
    interface IProduto
    {
        string Nome { get; set; }
    }

    // Ex.83: interface com método que retorna bool
    interface IValidavel
    {
        bool EstaValido();
    }

    class Cadastro : IProduto, IValidavel
    {
        public string Nome { get; set; }
        public Cadastro(string nome) { Nome = nome; }
        public bool EstaValido() => !string.IsNullOrWhiteSpace(Nome);
    }

    // Ex.84: interface usada como tipo de parâmetro (mostrada no método ImprimirDocumento)

    // Exercícios 85-89: Pagamento via interface IPagamento, com
    // PagamentoPix e PagamentoCartao, lista de IPagamento e método que recebe IPagamento.
    interface IPagamento
    {
        void Processar(decimal valor);
    }

    class PagamentoPix : IPagamento
    {
        public void Processar(decimal valor)
        {
            Console.WriteLine($"Pagamento de {valor:C2} processado via Pix.");
        }
    }

    class PagamentoCartao : IPagamento
    {
        public void Processar(decimal valor)
        {
            Console.WriteLine($"Pagamento de {valor:C2} processado via Cartão.");
        }
    }

    // Ex.90: polimorfismo usando interface + herança juntos
    abstract class PagamentoBase : IPagamento
    {
        public abstract void Processar(decimal valor);
        public void RegistrarLog(decimal valor)
        {
            Console.WriteLine($"[LOG] Pagamento de {valor:C2} registrado.");
        }
    }

    class PagamentoBoleto : PagamentoBase
    {
        public override void Processar(decimal valor)
        {
            RegistrarLog(valor);
            Console.WriteLine($"Pagamento de {valor:C2} processado via Boleto.");
        }
    }

    // ======================================================================
    // PROGRAMA PRINCIPAL — demonstra o uso de cada bloco
    // ======================================================================
    class Program
    {
        static void Main(string[] args)
        {
            DemonstrarBloco1();
            DemonstrarBloco2();
            DemonstrarBloco3();
            DemonstrarBloco4();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        static void DemonstrarBloco1()
        {
            Console.WriteLine("========== BLOCO 1 – CLASSES E ENCAPSULAMENTO ==========\n");

            Console.WriteLine("--- Ex.1-5: Pessoa ---");
            Pessoa p1 = new Pessoa("Ana");
            Pessoa p2 = new Pessoa("Bruno", -5); // idade negativa é corrigida para 0
            p1.Apresentar();
            p2.Apresentar();
            Console.WriteLine();

            Console.WriteLine("--- Ex.6-8: Produto ---");
            Produto produto = new Produto("Notebook", 3000m);
            produto.AplicarDesconto(10);
            Console.WriteLine($"Preço com desconto: {produto.Preco:C2}\n");

            Console.WriteLine("--- Ex.9-11: ContaBancaria ---");
            ContaBancaria conta = new ContaBancaria(100);
            conta.Depositar(50);
            conta.Sacar(200); // saldo insuficiente
            Console.WriteLine($"Saldo final: {conta.ConsultarSaldo()}\n");

            Console.WriteLine("--- Ex.12-13: Aluno ---");
            Aluno aluno = new Aluno(8.5);
            Console.WriteLine($"Aprovado: {aluno.Aprovado()}\n");

            Console.WriteLine("--- Ex.14: Propriedade somente leitura (Livro) ---");
            Livro livro = new Livro("Clean Code");
            Console.WriteLine($"Título: {livro.Titulo}\n");

            Console.WriteLine("--- Ex.15 e 24: private set + Id automático (Pedido) ---");
            Pedido pedido1 = new Pedido();
            Pedido pedido2 = new Pedido();
            Console.WriteLine($"Pedido 1 - Id: {pedido1.Id} | Pedido 2 - Id: {pedido2.Id}\n");

            Console.WriteLine("--- Ex.16: campo readonly (Configuracao) ---");
            Configuracao config = new Configuracao("SistemaAcademico");
            Console.WriteLine($"Sistema: {config.NomeSistema}\n");

            Console.WriteLine("--- Ex.17-18: constante e método estático ---");
            Console.WriteLine($"PI: {MatematicaUtil.PI}");
            Console.WriteLine($"Soma estática: {MatematicaUtil.Somar(4, 6)}\n");

            Console.WriteLine("--- Ex.19: contador estático de instâncias ---");
            new Usuario(); new Usuario(); new Usuario();
            Console.WriteLine($"Total de usuários criados: {Usuario.TotalDeInstancias}\n");

            Console.WriteLine("--- Ex.20: ToString() sobrescrito ---");
            Ponto ponto = new Ponto(3, 7);
            Console.WriteLine($"Ponto: {ponto}\n"); // usa o ToString() sobrescrito

            Console.WriteLine("--- Ex.21-22: Carro com this ---");
            Carro carro = new Carro("Civic");
            carro.Acelerar(40);
            Console.WriteLine($"{carro.Modelo} a {carro.VelocidadeAtual} km/h\n");

            Console.WriteLine("--- Ex.23: propriedade calculada ---");
            Retangulo retangulo = new Retangulo(5, 4);
            Console.WriteLine($"Área do retângulo: {retangulo.Area}\n");

            Console.WriteLine("--- Ex.25: expressão lambda ---");
            Calculadora calc = new Calculadora();
            Console.WriteLine($"Dobro de 9: {calc.Dobro(9)}\n");

            Console.WriteLine("--- Ex.26: parâmetro opcional ---");
            Saudacao saudacao = new Saudacao();
            Console.WriteLine(saudacao.Cumprimentar("Maria"));
            Console.WriteLine(saudacao.Cumprimentar("João", "Bom dia"));
            Console.WriteLine();

            Console.WriteLine("--- Ex.27: init-only property ---");
            Endereco endereco = new Endereco { Rua = "Rua das Flores", Cidade = "Mindelo" };
            Console.WriteLine($"{endereco.Rua}, {endereco.Cidade}\n");

            Console.WriteLine("--- Ex.28: record Cliente ---");
            Cliente cliente = new Cliente("Paulo", "paulo@email.com");
            Console.WriteLine(cliente); // records já têm ToString() automático
            Console.WriteLine();

            Console.WriteLine("--- Ex.29: string formatada ---");
            Nota nota = new Nota { Valor = 9.456 };
            Console.WriteLine(nota.ObterFormatada() + "\n");

            Console.WriteLine("--- Ex.30: encapsulamento completo (Funcionario) ---");
            Funcionario funcionario = new Funcionario("Carla", 3000m);
            funcionario.AumentarSalario(10);
            Console.WriteLine($"{funcionario.Nome} - Novo salário: {funcionario.Salario:C2}\n");
        }

        static void DemonstrarBloco2()
        {
            Console.WriteLine("========== BLOCO 2 – HERANÇA ==========\n");

            Console.WriteLine("--- Ex.31-36: Animal, Cachorro, Gato, polimorfismo ---");
            List<Animal> animais = new List<Animal>
            {
                new Cachorro("Rex"),
                new Gato("Mimi"),
                new Animal("Genérico")
            };
            foreach (Animal animal in animais)
                animal.EmitirSom(); // polimorfismo: cada um usa sua própria versão
            Console.WriteLine();

            Console.WriteLine("--- Ex.37-42: Veiculo, Carro, Moto ---");
            List<Veiculo> veiculos = new List<Veiculo>
            {
                new CarroVeiculo("Onix", 120),
                new Moto("CG 160", 120)
            };
            foreach (Veiculo veiculo in veiculos)
                Console.WriteLine($"{veiculo.Modelo} - Consumo: {veiculo.CalcularConsumo():F2} l");
            Console.WriteLine();

            Console.WriteLine("--- Ex.43-44: sealed e sealed override ---");
            Console.WriteLine($"Versão do utilitário (classe sealed): {Utilitario.Versao}");
            new FormaIntermediaria().Desenhar();
            Console.WriteLine();

            Console.WriteLine("--- Ex.45-48: herança em múltiplos níveis ---");
            Gerente gerente = new Gerente("Renato", 40, 8000m, 1500m);
            gerente.Apresentar(); // método herdado de Pessoa
            Console.WriteLine($"Salário: {gerente.Salario:C2} | Bônus: {gerente.Bonus:C2}\n");

            Console.WriteLine("--- Ex.49-52: protected e base.Metodo() ---");
            ContaEspecial contaEspecial = new ContaEspecial(500);
            contaEspecial.AdicionarBonus(100);
            contaEspecial.ExibirSaldo();
            Console.WriteLine();

            Console.WriteLine("--- Ex.53-55: Conta, ContaCorrente, ContaPoupanca ---");
            Conta cc = new ContaCorrente(100, 200);
            cc.Sacar(250); // usa o limite de cheque especial
            Console.WriteLine($"Saldo ContaCorrente: {cc.ConsultarSaldo()}");

            Conta cp = new ContaPoupanca(100);
            cp.Sacar(150); // saldo insuficiente
            Console.WriteLine($"Saldo ContaPoupanca: {cp.ConsultarSaldo()}\n");

            Console.WriteLine("--- Ex.56: hierarquia de 4 níveis ---");
            NivelA nivel = new NivelD();
            nivel.Exibir(); // polimorfismo: chama a versão de NivelD
            Console.WriteLine();

            Console.WriteLine("--- Ex.57-58: casting, is e as ---");
            Animal animalGenerico = new Cachorro("Bidu");
            if (animalGenerico is Cachorro) // Ex.58: operador "is"
                Console.WriteLine("animalGenerico é um Cachorro.");

            Cachorro cachorroConvertido = animalGenerico as Cachorro; // Ex.58: operador "as"
            if (cachorroConvertido != null)
                cachorroConvertido.EmitirSom();
            Console.WriteLine();

            Console.WriteLine("--- Ex.59-60: método com classe base como parâmetro ---");
            ApresentarAnimal(new Gato("Felix")); // Ex.59 e 60: polimorfismo via referência base
            Console.WriteLine();
        }

        // Ex.59: método que recebe a classe base (Animal) como parâmetro
        static void ApresentarAnimal(Animal animal)
        {
            Console.Write("Som do animal: ");
            animal.EmitirSom(); // Ex.60: polimorfismo via referência base
        }

        static void DemonstrarBloco3()
        {
            Console.WriteLine("========== BLOCO 3 – CLASSE ABSTRATA ==========\n");

            Console.WriteLine("--- Ex.61-65: Forma, Quadrado, Circulo ---");
            List<Forma> formas = new List<Forma>
            {
                new Quadrado(4),
                new Circulo(3)
            };
            foreach (Forma forma in formas)
                Console.WriteLine($"Área: {forma.CalcularArea():F2}");
            Console.WriteLine();

            Console.WriteLine("--- Ex.66-67: propriedade abstrata ---");
            FormaComNome triangulo = new Triangulo();
            Console.WriteLine($"Nome da forma: {triangulo.NomeForma}\n");

            Console.WriteLine("--- Ex.68-74: Funcionario abstrato ---");
            List<FuncionarioAbstrato> funcionarios = new List<FuncionarioAbstrato>
            {
                new Desenvolvedor("Igor"),
                new GerenteAbstrato("Sofia")
            };
            foreach (FuncionarioAbstrato f in funcionarios)
                f.ExibirDados();
            Console.WriteLine();

            Console.WriteLine("--- Ex.75: classe abstrata implementando interface ---");
            EntidadeBase entidade = new Produto75(1, "Peça de reposição");
            Console.WriteLine($"Id: {entidade.ObterId()} | Descrição: {entidade.Descricao()}\n");
        }

        static void DemonstrarBloco4()
        {
            Console.WriteLine("========== BLOCO 4 – INTERFACES E POLIMORFISMO ==========\n");

            Console.WriteLine("--- Ex.76-77: IImprimivel ---");
            IImprimivel documento = new Documento("Contrato de Locação");
            documento.Imprimir();
            Console.WriteLine();

            Console.WriteLine("--- Ex.78-80: IAutenticavel ---");
            IAutenticavel admin = new Administrador();
            IAutenticavel cliente = new ClienteAutenticavel();
            Console.WriteLine($"Admin autenticado: {admin.Autenticar("admin123")}");
            Console.WriteLine($"Cliente autenticado: {cliente.Autenticar("senhaErrada")}\n");

            Console.WriteLine("--- Ex.81: classe com duas interfaces ---");
            Relatorio relatorio = new Relatorio();
            relatorio.Imprimir();
            relatorio.Salvar();
            Console.WriteLine();

            Console.WriteLine("--- Ex.82-83: interface com propriedade e método bool ---");
            Cadastro cadastro = new Cadastro("Produto X");
            Console.WriteLine($"Nome: {cadastro.Nome} | Válido: {cadastro.EstaValido()}\n");

            Console.WriteLine("--- Ex.84: interface como parâmetro ---");
            ImprimirDocumento(documento);
            Console.WriteLine();

            Console.WriteLine("--- Ex.85-89: IPagamento, Pix, Cartão, lista ---");
            List<IPagamento> pagamentos = new List<IPagamento>
            {
                new PagamentoPix(),
                new PagamentoCartao()
            };
            foreach (IPagamento pagamento in pagamentos)
                pagamento.Processar(150.00m);
            Console.WriteLine();

            Console.WriteLine("--- Ex.90: polimorfismo com interface + herança ---");
            IPagamento boleto = new PagamentoBoleto();
            boleto.Processar(300.00m);
            Console.WriteLine();
        }

        // Ex.84: método que recebe uma interface como parâmetro
        static void ImprimirDocumento(IImprimivel item)
        {
            item.Imprimir();
        }
    }
}
