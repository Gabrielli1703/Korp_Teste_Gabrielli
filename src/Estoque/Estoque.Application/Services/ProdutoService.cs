using Estoque.Application.DTOs;
using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Estoque.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository;
    private readonly ILogger<ProdutoService> _logger;

    // Número máximo de novas tentativas em caso de conflito de concorrência otimista.
    private const int MaxTentativasConcorrencia = 3;

    public ProdutoService(IProdutoRepository repository, ILogger<ProdutoService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ProdutoResponse>> ListarAsync(CancellationToken ct = default)
    {
        var produtos = await _repository.ListarTodosAsync(ct);
        return produtos.Select(MapearParaResponse).ToList();
    }

    public async Task<Resultado<ProdutoResponse>> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var produto = await _repository.ObterPorIdAsync(id, ct);
        if (produto is null)
            return Resultado<ProdutoResponse>.Falha($"Produto {id} não encontrado.", "PRODUTO_NAO_ENCONTRADO");

        return Resultado<ProdutoResponse>.Ok(MapearParaResponse(produto));
    }

    public async Task<Resultado<ProdutoResponse>> CriarAsync(CriarProdutoRequest request, CancellationToken ct = default)
    {
        var existente = await _repository.ObterPorCodigoAsync(request.Codigo, ct);
        if (existente is not null)
            return Resultado<ProdutoResponse>.Falha(
                $"Já existe um produto com o código '{request.Codigo}'.", "CODIGO_DUPLICADO");

        var produto = new Produto(request.Codigo, request.Descricao, request.SaldoInicial);

        await _repository.AdicionarAsync(produto, ct);
        await _repository.SalvarAlteracoesAsync(ct);

        return Resultado<ProdutoResponse>.Ok(MapearParaResponse(produto));
    }

    public async Task<Resultado<ProdutoResponse>> BaixarSaldoAsync(int produtoId, int quantidade, CancellationToken ct = default)
    {
        // Requisito opcional: Tratamento de Concorrência.
        // Cenário: dois pedidos tentando baixar o saldo do mesmo produto ao mesmo tempo.
        // Estratégia: concorrência otimista (RowVersion) com algumas tentativas de reprocessamento.
        for (var tentativa = 1; tentativa <= MaxTentativasConcorrencia; tentativa++)
        {
            var produto = await _repository.ObterPorIdAsync(produtoId, ct);
            if (produto is null)
                return Resultado<ProdutoResponse>.Falha($"Produto {produtoId} não encontrado.", "PRODUTO_NAO_ENCONTRADO");

            try
            {
                produto.BaixarSaldo(quantidade);
                _repository.Atualizar(produto);
                await _repository.SalvarAlteracoesAsync(ct);

                return Resultado<ProdutoResponse>.Ok(MapearParaResponse(produto));
            }
            catch (SaldoInsuficienteException ex)
            {
                // Erro de regra de negócio: não adianta tentar de novo, o saldo é insuficiente.
                _logger.LogWarning(ex, "Falha ao baixar saldo do produto {ProdutoId}: saldo insuficiente.", produtoId);
                return Resultado<ProdutoResponse>.Falha(ex.Message, "SALDO_INSUFICIENTE");
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Conflito de concorrência otimista: outro processo alterou o produto entre a leitura e a gravação.
                // Registra a tentativa e deixa o laço 'for' tentar novamente com os dados mais recentes.
                _logger.LogWarning(ex,
                    "Conflito de concorrência ao baixar saldo do produto {ProdutoId}. Tentativa {Tentativa} de {MaxTentativas}.",
                    produtoId, tentativa, MaxTentativasConcorrencia);
            }
        }

        // Esgotadas as tentativas de reprocessamento por conflito de concorrência.
        _logger.LogError(
            "Não foi possível baixar o saldo do produto {ProdutoId} após {MaxTentativas} tentativas devido a conflitos de concorrência.",
            produtoId, MaxTentativasConcorrencia);

        return Resultado<ProdutoResponse>.Falha(
            "Não foi possível concluir a operação devido a conflitos de concorrência. Tente novamente.",
            "CONFLITO_CONCORRENCIA");
    }

    public async Task<Resultado<ProdutoResponse>> RepassarSaldoAsync(int produtoId, int quantidade, CancellationToken ct = default)
    {
        for (var tentativa = 1; tentativa <= MaxTentativasConcorrencia; tentativa++)
        {
            var produto = await _repository.ObterPorIdAsync(produtoId, ct);
            if (produto is null)
                return Resultado<ProdutoResponse>.Falha($"Produto {produtoId} não encontrado.", "PRODUTO_NAO_ENCONTRADO");

            try
            {
                produto.RepassarSaldo(quantidade);
                _repository.Atualizar(produto);
                await _repository.SalvarAlteracoesAsync(ct);

                return Resultado<ProdutoResponse>.Ok(MapearParaResponse(produto));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex,
                    "Conflito de concorrência ao repassar saldo do produto {ProdutoId}. Tentativa {Tentativa} de {MaxTentativas}.",
                    produtoId, tentativa, MaxTentativasConcorrencia);
            }
        }

        _logger.LogError(
            "Não foi possível repassar o saldo do produto {ProdutoId} após {MaxTentativas} tentativas devido a conflitos de concorrência.",
            produtoId, MaxTentativasConcorrencia);

        return Resultado<ProdutoResponse>.Falha(
            "Não foi possível concluir a operação devido a conflitos de concorrência. Tente novamente.",
            "CONFLITO_CONCORRENCIA");
    }

    private static ProdutoResponse MapearParaResponse(Produto produto)
        => new(produto.Id, produto.Codigo, produto.Descricao, produto.Saldo);
}