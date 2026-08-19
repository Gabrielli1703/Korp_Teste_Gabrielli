using Faturamento.Domain.Entities;

namespace Faturamento.Domain.Repositories;

/// <summary>
/// Abstração de persistência para NotaFiscal. Definida no Domínio (Dependency Inversion),
/// implementada na camada de Infrastructure.
/// </summary>
public interface INotaFiscalRepository
{
    Task<NotaFiscal?> ObterPorIdAsync(int id, CancellationToken ct = default);
    Task<NotaFiscal?> ObterPorNumeroAsync(int numero, CancellationToken ct = default);
    Task<IReadOnlyList<NotaFiscal>> ListarTodosAsync(CancellationToken ct = default);
    Task AdicionarAsync(NotaFiscal notaFiscal, CancellationToken ct = default);
    void Atualizar(NotaFiscal notaFiscal);

    /// <summary>
    /// Persiste as alterações pendentes (Unit of Work).
    /// </summary>
    Task<int> SalvarAlteracoesAsync(CancellationToken ct = default);
}