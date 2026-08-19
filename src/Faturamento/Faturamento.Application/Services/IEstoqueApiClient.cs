namespace Faturamento.Application.Services;

/// <summary>
/// Abstração de comunicação com o microsserviço de Estoque.
/// Implementada na camada de Infrastructure usando HttpClient.
/// </summary>
public interface IEstoqueApiClient
{
    /// <summary>
    /// Solicita ao Estoque a baixa de saldo de um produto.
    /// Retorna false se a comunicação falhar ou o Estoque recusar a operação.
    /// </summary>
    Task<(bool Sucesso, string? MensagemErro)> BaixarSaldoAsync(int produtoId, int quantidade, CancellationToken ct = default);

    /// <summary>
    /// Solicita ao Estoque o repasse (estorno) de saldo de um produto.
    /// Usado para compensação quando uma impressão de nota falha no meio do processo.
    /// </summary>
    Task<(bool Sucesso, string? MensagemErro)> RepassarSaldoAsync(int produtoId, int quantidade, CancellationToken ct = default);
}