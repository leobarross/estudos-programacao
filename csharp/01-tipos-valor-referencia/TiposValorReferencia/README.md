# Aula 01 — Tipos por Valor e por Referência

## Objetivos

- Compreender tipos por valor e por referência.
- Entender a atribuição entre variáveis.
- Diferenciar alterações de objetos e referências.
- Compreender Shallow Copy e Deep Copy.

## Tipos por valor (Value Types)

A atribuição realiza uma cópia do valor. Alterar uma variável não interfere na outra.

Exemplos: int, decimal, bool, double, DateTime, struct e enum.

```csharp
int a = 10;
int b = a;

b = 20;

// a = 10
// b = 20
```

## Tipos por referência (Reference Types)

A atribuição copia a referência ao objeto, não o objeto em si.

```csharp
var produtoA = new Produto { Preco = 100 };
var produtoB = produtoA;

produtoB.Preco = 200;

// produtoA.Preco = 200
// produtoB.Preco = 200
```

## Alteração de objetos e referências

| Instrução                | Comportamento                   |
| ------------------------ | ------------------------------- |
| produtoB = produtoA      | Copia a referência              |
| produtoB.Preco = 200     | Modifica o objeto               |
| produtoB = new Produto() | Referencia um novo objeto       |
| produtoB = null          | Remove a referência da variável |

## Shallow Copy (Cópia superficial)

Cria uma nova lista, mas mantém as referências aos objetos originais.

```csharp
var listaB = new List<Produto>(listaA);
```

Adicionar ou remover elementos de uma lista não altera a outra. Entretanto, modificar um objeto compartilhado afeta ambas.

## Deep Copy (Cópia profunda)

Cria cópias independentes dos objetos, incluindo seus objetos internos mutáveis, quando existirem.

```csharp
var listaB = new List<Produto>();

foreach (var produto in listaA)
{
    listaB.Add(new Produto
    {
        Nome = produto.Nome,
        Preco = produto.Preco
    });
}
```

## Exercício prático

Simular um desconto de 10% em um produto sem modificar os dados do produto original.

O exercício foi implementado no projeto TiposValorReferencia.

## Pontos para revisão

- Diferença entre copiar uma coleção e copiar seus objetos.
- Diferença entre modificar um objeto e modificar uma referência.
- Shallow Copy e Deep Copy.
- Atenção aos operadores de atribuição.

## Referências

- [Microsoft Learn — Sistema de tipos do C#](https://learn.microsoft.com/pt-br/dotnet/csharp/fundamentals/types/)
