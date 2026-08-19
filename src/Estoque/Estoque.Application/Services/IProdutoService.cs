using Estoque.Application.DTOs;

namespace Estoque.Application.Services;

public interface IProdutoService
{
    Task<IReadOnlyList<ProdutoResponse>> ListarAsync(CancellationToken ct = default);
    Task<Resultado<ProdutoResponse>> ObterPorIdAsync(int id, CancellationToken ct = default);
    Task<Resultado<ProdutoResponse>> CriarAsync(CriarProdutoRequest request, CancellationToken ct = default);

    /// <summary>
    /// Baixa saldo de um produto. Usado internamente pelo fluxo de emissão de Nota Fiscal
    /// (chamado pelo serviço de Faturamento via HTTP).
    /// </summary>
    Task<Resultado<ProdutoResponse>> BaixarSaldoAsync(int produtoId, int quantidade, CancellationToken ct = default);

    /// <summary>
    /// Repõe saldo de um produto — usado em cenários de compensação/rollback.
    /// </summary>
    Task<Resultado<ProdutoResponse>> RepassarSaldoAsync(int produtoId, int quantidade, CancellationToken ct = default);
}