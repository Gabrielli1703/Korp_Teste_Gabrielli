using Estoque.Application.DTOs;
using Estoque.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Api.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutosController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    /// <summary>Lista todos os produtos cadastrados.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProdutoResponse>>> Listar(CancellationToken ct)
    {
        var produtos = await _produtoService.ListarAsync(ct);
        return Ok(produtos);
    }

    /// <summary>Obtém um produto pelo Id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoResponse>> ObterPorId(int id, CancellationToken ct)
    {
        var resultado = await _produtoService.ObterPorIdAsync(id, ct);
        if (!resultado.Sucesso)
            return NotFound(new { erro = resultado.Mensagem, codigo = resultado.Codigo });

        return Ok(resultado.Valor);
    }

    /// <summary>Cadastra um novo produto.</summary>
    [HttpPost]
    public async Task<ActionResult<ProdutoResponse>> Criar([FromBody] CriarProdutoRequest request, CancellationToken ct)
    {
        var resultado = await _produtoService.CriarAsync(request, ct);
        if (!resultado.Sucesso)
            return Conflict(new { erro = resultado.Mensagem, codigo = resultado.Codigo });

        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Valor!.Id }, resultado.Valor);
    }

    /// <summary>
    /// Baixa saldo do produto. Endpoint interno, consumido pelo Serviço de Faturamento
    /// durante a impressão de uma Nota Fiscal.
    /// </summary>
    [HttpPost("{id:int}/baixar-saldo")]
    public async Task<ActionResult<ProdutoResponse>> BaixarSaldo(
        int id, [FromBody] AtualizarSaldoRequest request, CancellationToken ct)
    {
        var resultado = await _produtoService.BaixarSaldoAsync(id, request.Quantidade, ct);
        if (!resultado.Sucesso)
        {
            return resultado.Codigo switch
            {
                "PRODUTO_NAO_ENCONTRADO" => NotFound(new { erro = resultado.Mensagem, codigo = resultado.Codigo }),
                "SALDO_INSUFICIENTE" => UnprocessableEntity(new { erro = resultado.Mensagem, codigo = resultado.Codigo }),
                _ => Conflict(new { erro = resultado.Mensagem, codigo = resultado.Codigo })
            };
        }

        return Ok(resultado.Valor);
    }

    /// <summary>Repõe saldo do produto (ex: compensação em caso de rollback no Faturamento).</summary>
    [HttpPost("{id:int}/repassar-saldo")]
    public async Task<ActionResult<ProdutoResponse>> RepassarSaldo(
        int id, [FromBody] AtualizarSaldoRequest request, CancellationToken ct)
    {
        var resultado = await _produtoService.RepassarSaldoAsync(id, request.Quantidade, ct);
        if (!resultado.Sucesso)
            return NotFound(new { erro = resultado.Mensagem, codigo = resultado.Codigo });

        return Ok(resultado.Valor);
    }
}