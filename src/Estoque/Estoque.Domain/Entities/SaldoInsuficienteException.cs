namespace Estoque.Domain.Entities;

/// <summary>
/// Exceção de domínio lançada quando se tenta baixar do estoque
/// uma quantidade maior do que o saldo disponível do produto.
/// </summary>
public class SaldoInsuficienteException : Exception
{
    public string CodigoProduto { get; }
    public int SaldoDisponivel { get; }
    public int QuantidadeSolicitada { get; }

    public SaldoInsuficienteException(string codigoProduto, int saldoDisponivel, int quantidadeSolicitada)
        : base($"Saldo insuficiente para o produto '{codigoProduto}'. " +
               $"Disponível: {saldoDisponivel}, solicitado: {quantidadeSolicitada}.")
    {
        CodigoProduto = codigoProduto;
        SaldoDisponivel = saldoDisponivel;
        QuantidadeSolicitada = quantidadeSolicitada;
    }
}