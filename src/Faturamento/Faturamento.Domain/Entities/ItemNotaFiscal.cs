namespace Faturamento.Domain.Entities;

public class ItemNotaFiscal
{
    public int Id { get; private set; }
    public int ProdutoId { get; private set; }
    public string DescricaoProduto { get; private set; } = string.Empty;
    public int Quantidade { get; private set; }

    protected ItemNotaFiscal() { } // exigido pelo Entity Framework

    public ItemNotaFiscal(int produtoId, string descricaoProduto, int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.");

        ProdutoId = produtoId;
        DescricaoProduto = descricaoProduto;
        Quantidade = quantidade;
    }
}