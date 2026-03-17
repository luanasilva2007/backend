// instanciando o objeto
Gerente ger = new Gerente()
{
    Matricula = "fn-001",
    Nome = "Roberto",
    Email = "admin@senaistore.com",
    Senha = "1234"
};

List<Cliente> clientes = new List<Cliente>()
{
    new Cliente {Nome = "Julio da Silva", CPF = "123.456.789-00", Email = "Julio@email.com"},
    new Cliente {Nome = "Paulo Ferreira", CPF = "111.222.333-44", Email = "Paulo@email.com"},
    new Cliente {Nome = "Daniele Souza", CPF = "555.777.888-99", Email = "Dani@email.com"},
};

Produto Catalogo = new Produto();

bool Logado = false;

while (!Logado)  // Login do Sistema
{
    Console.WriteLine($"=== Login Gerente ===");
    Console.Write("Email: ");
    string emailImput = Console.ReadLine()!;
    Console.Write($"Senha: ");
    string senhaImput = Console.ReadLine()!;

    if (emailImput == ger.Email && senhaImput == ger.Senha)
    {
        Logado = true;
        Console.WriteLine($"Login realizado com sucesso!\n");
    }
    else
    {
        Console.WriteLine($"Login e senha incorretos. Tente novamente.\n");

    }
}

bool sair = false;

while (!sair)
{
    Console.WriteLine($"=== Menu Principal ===");
    Console.WriteLine($"1 - Cadastrar produto");
    Console.WriteLine($"2 - Remover produto");
    Console.WriteLine($"3 - Listar produto");
    Console.WriteLine($"4 - Listar Clientes");
    Console.WriteLine($"0 - Sair");

    Console.Write($"Escolha uma opção: ");
    string opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":

            Produto novoProduto = new Produto();

            Console.WriteLine($"Digite o nome do produto: ");
            novoProduto.Nome = Console.ReadLine()!;

            Console.WriteLine($"Digite a categoria do produto: ");
            novoProduto.Categoria = Console.ReadLine()!;

            Console.WriteLine($"Digite o preço: ");
            decimal preco = decimal.Parse(Console.ReadLine()!);
            novoProduto.Preco = preco;

            Catalogo.CadastrarProduto(novoProduto);
            break;

        case "2":

            if (Catalogo.ListaVazia())
            {
                Console.WriteLine($"Nenhum produto cadastrado.");
                break;
            }

            Console.WriteLine($"Digite o Id do produto para remover: ");
            int idRemover;

            if (int.TryParse(Console.ReadLine(), out idRemover))
            {
                Catalogo.RemoverProduto(idRemover);
            }
            else
            {
                Console.WriteLine($"Id invalido.");
            }
            break;

        case "3":
            Catalogo.ListarProdutos();
            break;

        case "4":
            Console.WriteLine($"=== Lista de Clientes ===");
            int i = 1;
            foreach (var Cli in clientes)
            {
                Console.WriteLine($"{i}. Nome: {Cli.Nome} | CPF: {Cli.CPF} | Email: {Cli.Email}");
                i++;
            }
            Console.WriteLine();
            break;

        case "0":
            sair = true;
             Console.WriteLine($"Saindo do Sistema...");
            break;

        default:
            Console.WriteLine($"Opção invalida. Tente novamente.\n");
            break;
    }
}
