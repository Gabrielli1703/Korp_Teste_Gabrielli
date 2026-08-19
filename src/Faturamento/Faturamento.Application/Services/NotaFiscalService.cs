using Faturamento.Application.DTOs;
using Faturamento.Domain.Entities;
using Faturamento.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Faturamento.Application.Services;

public class NotaFiscalService : INotaFiscalService
{
    private readonly INotaFiscalRepository _repository;
    private readonly IEstoqueApiClient _estoqueApiClient;
    private readonly ILogger<NotaFiscalService> _logger;

    public NotaFiscalService(
        INotaFiscalRepository repository,
        IEstoqueApiClient estoqueApiClient,
        ILogger<NotaFiscalService> logger)
    {
        _repository = repository;
        _estoqueApiClient = estoqueApiClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<NotaFiscalResponse>> ListarAsync(CancellationToken ct = default)
    {
        var notas = await _repository.ListarTodosAsync(ct);
        return notas.Select(MapearParaResponse).ToList();
    }

    public async Task<Resultado<NotaFiscalResponse>> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var nota = await _repository.ObterPorIdAsync(id, ct);
        if (nota is null)
            return Resultado<NotaFiscalResponse>.Falha($"Nota fiscal {id} não encontrada.", "NOTA_NAO_ENCONTRADA");

        return Resultado<NotaFiscalResponse>.Ok(MapearParaResponse(nota));
    }

    public async Task<Resultado<NotaFiscalResponse>> CriarAsync(CancellationToken ct = default)
{
    var todas = await _repository.ListarTodosAsync(ct);
    var proximoNumero = todas.Count == 0 ? 1 : todas.Max(n => n.Numero) + 1;

    var nota = new NotaFiscal(proximoNumero);

    await _repository.AdicionarAsync(nota, ct);
    await _repository.SalvarAlteracoesAsync(ct);

    return Resultado<NotaFiscalResponse>.Ok(MapearParaResponse(nota));
}

    public async Task<Resultado<NotaFiscalResponse>> AdicionarItemAsync(int notaId, AdicionarItemRequest request, CancellationToken ct = default)
    {
        var nota = await _repository.ObterPorIdAsync(notaId, ct);
        if (nota is null)
            return Resultado<NotaFiscalResponse>.Falha($"Nota fiscal {notaId} não encontrada.", "NOTA_NAO_ENCONTRADA");

        try
        {
            nota.AdicionarItem(request.ProdutoId, request.DescricaoProduto, request.Quantidade);
        }
        catch (InvalidOperationException ex)
        {
            return Resultado<NotaFiscalResponse>.Falha(ex.Message, "OPERACAO_INVALIDA");
        }

        _repository.Atualizar(nota);
        await _repository.SalvarAlteracoesAsync(ct);

        return Resultado<NotaFiscalResponse>.Ok(MapearParaResponse(nota));
    }

    public async Task<Resultado<NotaFiscalResponse>> ImprimirAsync(int notaId, CancellationToken ct = default)
    {
        var nota = await _repository.ObterPorIdAsync(notaId, ct);
        if (nota is null)
            return Resultado<NotaFiscalResponse>.Falha($"Nota fiscal {notaId} não encontrada.", "NOTA_NAO_ENCONTRADA");

        if (nota.Status != StatusNotaFiscal.Aberta)
            return Resultado<NotaFiscalResponse>.Falha(
                "Somente notas com status Aberta podem ser impressas.", "OPERACAO_INVALIDA");

        if (nota.Itens.Count == 0)
            return Resultado<NotaFiscalResponse>.Falha(
                "Não é possível imprimir uma nota sem itens.", "OPERACAO_INVALIDA");

        // Guarda os itens cujo saldo já foi baixado com sucesso, para eventual compensação.
        var itensBaixados = new List<ItemNotaFiscal>();

        foreach (var item in nota.Itens)
        {
            var (sucesso, mensagemErro) = await _estoqueApiClient.BaixarSaldoAsync(item.ProdutoId, item.Quantidade, ct);

            if (!sucesso)
            {
                _logger.LogError(
                    "Falha ao baixar saldo do produto {ProdutoId} durante impressão da nota {NotaId}: {Erro}",
                    item.ProdutoId, notaId, mensagemErro);

                // Requisito obrigatório: Tratamento de Falhas.
                // Desfaz (compensa) as baixas já realizadas nesta operação, mantendo a nota Aberta.
                await CompensarBaixasAsync(itensBaixados, ct);

                return Resultado<NotaFiscalResponse>.Falha(
                    $"Não foi possível concluir a impressão: falha ao comunicar com o serviço de Estoque para o produto {item.ProdutoId}. " +
                    "A nota permanece Aberta e nenhuma baixa de saldo foi mantida.",
                    "FALHA_COMUNICACAO_ESTOQUE");
            }

            itensBaixados.Add(item);
        }

        nota.Fechar();
        _repository.Atualizar(nota);
        await _repository.SalvarAlteracoesAsync(ct);

        return Resultado<NotaFiscalResponse>.Ok(MapearParaResponse(nota));
    }

    /// <summary>
    /// Compensação: repassa (estorna) o saldo dos itens já baixados quando a impressão
    /// falha no meio do processo, evitando saldo "preso" no Estoque sem nota fechada correspondente.
    /// </summary>
    private async Task CompensarBaixasAsync(List<ItemNotaFiscal> itensBaixados, CancellationToken ct)
    {
        foreach (var item in itensBaixados)
        {
            var (sucesso, mensagemErro) = await _estoqueApiClient.RepassarSaldoAsync(item.ProdutoId, item.Quantidade, ct);

            if (!sucesso)
            {
                // Se até a compensação falhar, registramos um erro crítico para investigação manual.
                _logger.LogCritical(
                    "FALHA CRÍTICA: não foi possível compensar (repassar) o saldo do produto {ProdutoId}. " +
                    "Intervenção manual necessária. Erro: {Erro}",
                    item.ProdutoId, mensagemErro);
            }
        }
    }

    private static NotaFiscalResponse MapearParaResponse(NotaFiscal nota)
        => new(
            nota.Id,
            nota.Numero,
            nota.Status.ToString(),
            nota.DataCriacao,
            nota.Itens.Select(i => new ItemNotaFiscalResponse(i.ProdutoId, i.DescricaoProduto, i.Quantidade)).ToList());
}