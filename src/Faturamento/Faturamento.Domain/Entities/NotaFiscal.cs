namespace Faturamento.Domain.Entities;

public class NotaFiscal
{
    public int Id { get; private set; }
    public int Numero { get; private set; }
    public StatusNotaFiscal Status { get; private set; }
    public DateTime DataCriacao { get; private set; }

    private readonly List<ItemNotaFiscal> _itens = new();
    public IReadOnlyCollection<ItemNotaFiscal> Itens => _itens.AsReadOnly();

    protected NotaFiscal() { } // exigido pelo Entity Framework

    public NotaFiscal(int numero)
    {
        Numero = numero;
        Status = StatusNotaFiscal.Aberta;
        DataCriacao = DateTime.UtcNow;
    }

    public void AdicionarItem(int produtoId, string descricaoProduto, int quantidade)
    {
        if (Status != StatusNotaFiscal.Aberta)
            throw new InvalidOperationException("Não é possível adicionar itens a uma nota que não está Aberta.");

        _itens.Add(new ItemNotaFiscal(produtoId, descricaoProduto, quantidade));
    }

    public void Fechar()
    {
        if (Status != StatusNotaFiscal.Aberta)
            throw new InvalidOperationException("Somente notas Abertas podem ser fechadas.");

        if (_itens.Count == 0)
            throw new InvalidOperationException("Não é possível fechar uma nota sem itens.");

        Status = StatusNotaFiscal.Fechada;
    }
}