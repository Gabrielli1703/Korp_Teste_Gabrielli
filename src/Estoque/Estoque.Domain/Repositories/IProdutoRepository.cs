using Estoque.Domain.Entities;

namespace Estoque.Domain.Repositories;

/// <summary>
/// Abstração de persistência para Produto. Definida no Domínio (Dependency Inversion),
/// implementada na camada de Infrastructure.
/// </summary>
public interface IProdutoRepository
{
    Task<Produto?> ObterPorIdAsync(int id, CancellationToken ct = default);
    Task<Produto?> ObterPorCodigoAsync(string codigo, CancellationToken ct = default);
    Task<IReadOnlyList<Produto>> ListarTodosAsync(CancellationToken ct = default);
    Task AdicionarAsync(Produto produto, CancellationToken ct = default);
    void Atualizar(Produto produto);

    /// <summary>
    /// Persiste as alterações pendentes (Unit of Work).
    /// </summary>
    Task<int> SalvarAlteracoesAsync(CancellationToken ct = default);
}