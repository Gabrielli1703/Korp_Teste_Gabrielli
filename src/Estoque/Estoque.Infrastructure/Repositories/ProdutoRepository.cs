using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;
using Estoque.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly EstoqueDbContext _context;

    public ProdutoRepository(EstoqueDbContext context)
    {
        _context = context;
    }

    public async Task<Produto?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Produto?> ObterPorCodigoAsync(string codigo, CancellationToken ct = default)
        => await _context.Produtos.FirstOrDefaultAsync(p => p.Codigo == codigo, ct);

    public async Task<IReadOnlyList<Produto>> ListarTodosAsync(CancellationToken ct = default)
        // Exemplo de uso de LINQ (OrderBy) sobre o DbSet, conforme pedido no detalhamento técnico.
        => await _context.Produtos
            .OrderBy(p => p.Codigo)
            .ToListAsync(ct);

    public async Task AdicionarAsync(Produto produto, CancellationToken ct = default)
        => await _context.Produtos.AddAsync(produto, ct);

    public void Atualizar(Produto produto)
        => _context.Produtos.Update(produto);

    public async Task<int> SalvarAlteracoesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}