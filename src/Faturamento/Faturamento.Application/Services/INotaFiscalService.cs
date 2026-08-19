using Faturamento.Application.DTOs;

namespace Faturamento.Application.Services;

public interface INotaFiscalService
{
    Task<IReadOnlyList<NotaFiscalResponse>> ListarAsync(CancellationToken ct = default);
    Task<Resultado<NotaFiscalResponse>> ObterPorIdAsync(int id, CancellationToken ct = default);
Task<Resultado<NotaFiscalResponse>> CriarAsync(CancellationToken ct = default);
    Task<Resultado<NotaFiscalResponse>> AdicionarItemAsync(int notaId, AdicionarItemRequest request, CancellationToken ct = default);

    /// <summary>
    /// "Imprime" a nota: valida que está Aberta, chama o Estoque para baixar o saldo
    /// de cada item, e só então fecha a nota. Em caso de falha na comunicação com o
    /// Estoque, a nota permanece Aberta e um erro claro é retornado ao usuário.
    /// </summary>
    Task<Resultado<NotaFiscalResponse>> ImprimirAsync(int notaId, CancellationToken ct = default);
}