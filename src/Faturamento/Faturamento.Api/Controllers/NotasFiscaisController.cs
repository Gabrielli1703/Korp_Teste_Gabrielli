using Faturamento.Application.DTOs;
using Faturamento.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Faturamento.Api.Controllers;

[ApiController]
[Route("api/notasfiscais")]
public class NotasFiscaisController : ControllerBase
{
    private readonly INotaFiscalService _notaFiscalService;

    public NotasFiscaisController(INotaFiscalService notaFiscalService)
    {
        _notaFiscalService = notaFiscalService;
    }

    /// <summary>Lista todas as notas fiscais.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NotaFiscalResponse>>> Listar(CancellationToken ct)
    {
        var notas = await _notaFiscalService.ListarAsync(ct);
        return Ok(notas);
    }

    /// <summary>Obtém uma nota fiscal pelo Id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<NotaFiscalResponse>> ObterPorId(int id, CancellationToken ct)
    {
        var resultado = await _notaFiscalService.ObterPorIdAsync(id, ct);
        if (!resultado.Sucesso)
            return NotFound(new { erro = resultado.Mensagem, codigo = resultado.Codigo });

        return Ok(resultado.Valor);
    }

    /// <summary>Cria uma nova nota fiscal (nasce com status Aberta).</summary>
    [HttpPost]
public async Task<ActionResult<NotaFiscalResponse>> Criar(CancellationToken ct)
{
    var resultado = await _notaFiscalService.CriarAsync(ct);
    if (!resultado.Sucesso)
        return Conflict(new { erro = resultado.Mensagem, codigo = resultado.Codigo });

    return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Valor!.Id }, resultado.Valor);
}

    /// <summary>Adiciona um item (produto + quantidade) a uma nota fiscal Aberta.</summary>
    [HttpPost("{id:int}/itens")]
    public async Task<ActionResult<NotaFiscalResponse>> AdicionarItem(
        int id, [FromBody] AdicionarItemRequest request, CancellationToken ct)
    {
        var resultado = await _notaFiscalService.AdicionarItemAsync(id, request, ct);
        if (!resultado.Sucesso)
        {
            return resultado.Codigo switch
            {
                "NOTA_NAO_ENCONTRADA" => NotFound(new { erro = resultado.Mensagem, codigo = resultado.Codigo }),
                _ => UnprocessableEntity(new { erro = resultado.Mensagem, codigo = resultado.Codigo })
            };
        }

        return Ok(resultado.Valor);
    }

    /// <summary>
    /// "Imprime" a nota fiscal: baixa o saldo dos produtos no Estoque e fecha a nota.
    /// Em caso de falha na comunicação com o Estoque, a nota permanece Aberta.
    /// </summary>
    [HttpPost("{id:int}/imprimir")]
    public async Task<ActionResult<NotaFiscalResponse>> Imprimir(int id, CancellationToken ct)
    {
        var resultado = await _notaFiscalService.ImprimirAsync(id, ct);
        if (!resultado.Sucesso)
        {
            return resultado.Codigo switch
            {
                "NOTA_NAO_ENCONTRADA" => NotFound(new { erro = resultado.Mensagem, codigo = resultado.Codigo }),
                "FALHA_COMUNICACAO_ESTOQUE" => StatusCode(503, new { erro = resultado.Mensagem, codigo = resultado.Codigo }),
                _ => UnprocessableEntity(new { erro = resultado.Mensagem, codigo = resultado.Codigo })
            };
        }

        return Ok(resultado.Valor);
    }
}