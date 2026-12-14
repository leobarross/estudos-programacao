using TiposValorReferencia;

var produtoA = new Produto
{
    Nome = "Notebook",
    Preco = 3000
};

var produtoB = new Produto
{
    Nome = produtoA.Nome,
    Preco = produtoA.Preco
};

produtoB.Preco *= 0.90m;

Console.WriteLine($"Produto original: {produtoA.Nome} - R$ {produtoA.Preco:N2}");
Console.WriteLine($"Produto com desconto: {produtoB.Nome} - R$ {produtoB.Preco:N2}");