using Faturamento.Domain.Entities;
using Faturamento.Domain.Repositories;
using Faturamento.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Faturamento.Infrastructure.Repositories;

public class NotaFiscalRepository : INotaFiscalRepository
{
    private readonly FaturamentoDbContext _context;

    public NotaFiscalRepository(FaturamentoDbContext context)
    {
        _context = context;
    }

    public async Task<NotaFiscal?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => await _context.NotasFiscais
            .Include(n => n.Itens)
            .FirstOrDefaultAsync(n => n.Id == id, ct);

    public async Task<NotaFiscal?> ObterPorNumeroAsync(int numero, CancellationToken ct = default)
        => await _context.NotasFiscais
            .Include(n => n.Itens)
            .FirstOrDefaultAsync(n => n.Numero == numero, ct);

    public async Task<IReadOnlyList<NotaFiscal>> ListarTodosAsync(CancellationToken ct = default)
        => await _context.NotasFiscais
            .Include(n => n.Itens)
            .OrderBy(n => n.Numero)
            .ToListAsync(ct);

    public async Task AdicionarAsync(NotaFiscal notaFiscal, CancellationToken ct = default)
        => await _context.NotasFiscais.AddAsync(notaFiscal, ct);

    public void Atualizar(NotaFiscal notaFiscal)
        => _context.NotasFiscais.Update(notaFiscal);

    public async Task<int> SalvarAlteracoesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}