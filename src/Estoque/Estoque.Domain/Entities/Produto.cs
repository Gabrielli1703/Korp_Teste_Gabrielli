namespace Estoque.Domain.Entities;

/// <summary>
/// Representa um produto disponível para uso em Notas Fiscais.
/// Concentra as regras de negócio relacionadas ao saldo em estoque.
/// </summary>
public class Produto
{
    public int Id { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public int Saldo { get; private set; }

    /// <summary>
    /// Token de concorrência (concorrência otimista).
    /// Usado pelo EF Core para detectar alterações simultâneas no mesmo registro
    /// (requisito opcional: Tratamento de Concorrência).
    /// </summary>
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    // Construtor exigido pelo EF Core
    protected Produto() { }

    public Produto(string codigo, string descricao, int saldoInicial)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("Código do produto é obrigatório.", nameof(codigo));

        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição do produto é obrigatória.", nameof(descricao));

        if (saldoInicial < 0)
            throw new ArgumentException("Saldo inicial não pode ser negativo.", nameof(saldoInicial));

        Codigo = codigo;
        Descricao = descricao;
        Saldo = saldoInicial;
    }

    /// <summary>
    /// Baixa uma quantidade do saldo do produto.
    /// Lança exceção de domínio caso o saldo seja insuficiente.
    /// </summary>
    public void BaixarSaldo(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade a baixar deve ser maior que zero.", nameof(quantidade));

        if (Saldo < quantidade)
            throw new SaldoInsuficienteException(Codigo, Saldo, quantidade);

        Saldo -= quantidade;
    }

    /// <summary>
    /// Repõe (estorna) uma quantidade ao saldo do produto.
    /// Útil em cenários de rollback/compensação caso o Faturamento precise desfazer uma operação.
    /// </summary>
    public void RepassarSaldo(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade a repassar deve ser maior que zero.", nameof(quantidade));

        Saldo += quantidade;
    }

    public void AtualizarDescricao(string novaDescricao)
    {
        if (string.IsNullOrWhiteSpace(novaDescricao))
            throw new ArgumentException("Descrição não pode ser vazia.", nameof(novaDescricao));

        Descricao = novaDescricao;
    }
}