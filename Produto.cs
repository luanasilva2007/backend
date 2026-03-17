class Produto
{

    private static int contadorId = 1;

    public int Id { get; set; }
    public string? Nome { get; set; }
    public string? Categoria { get; set; }
    public decimal Preco { get; set; }

    private List<Produto> produtos = new List<Produto>();

    public void CadastrarProduto(Produto produtoParaCadastrar)
    {
        produtoParaCadastrar.Id = contadorId++;
        produtos.Add(produtoParaCadastrar);

        string PrecoFormatado = produtoParaCadastrar.Preco.ToString("F2");
        Console.WriteLine($"Produto Cadastrado Com Sucesso! Id: {produtoParaCadastrar.Id} | Nome: {produtoParaCadastrar.Nome} | Preço: R$ {PrecoFormatado}");

    }

    public void RemoverProduto(int id)
    {
        Produto? prod = produtos.Find(p => p.Id == id);

        if (prod != null)
        {
            produtos.Remove(prod);
            Console.WriteLine($"Produto Foi Removido Com Sucesso! \n");

        }
        else
        {
            Console.WriteLine($"Produto Não Encontrado.\n");
        }
    }

    public void ListarProdutos()
    {
        Console.WriteLine($"=== Lista De Produtos ===");

        if (produtos.Count == 0)
        {
            Console.WriteLine($"Nenhum Produto Cadastrado.\n");
            return;
        }

        foreach (var item in produtos)
        {
            string PrecoFormatado = item.Preco.ToString("F2");
            Console.WriteLine($"Id: {item.Id} | Nome: {item.Nome} | Categoria: {item.Categoria} | Preço: {PrecoFormatado}");

        }

    }

    public bool ListaVazia()
    {
        return produtos.Count == 0; // retorna true:verdadeiro ou false:falso
    }
}