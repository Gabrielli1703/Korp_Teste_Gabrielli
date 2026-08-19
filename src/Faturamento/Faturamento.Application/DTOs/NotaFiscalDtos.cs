namespace Faturamento.Application.DTOs;

public record AdicionarItemRequest(int ProdutoId, string DescricaoProduto, int Quantidade);

public record ItemNotaFiscalResponse(int ProdutoId, string DescricaoProduto, int Quantidade);

public record NotaFiscalResponse(
    int Id,
    int Numero,
    string Status,
    DateTime DataCriacao,
    IReadOnlyList<ItemNotaFiscalResponse> Itens);

/// <summary>
/// Resultado padronizado de operações de negócio (Result Pattern),
/// evitando o uso de exceções para fluxo de controle esperado.
/// </summary>
public class Resultado<T>
{
    public bool Sucesso { get; }
    public T? Valor { get; }
    public string? Mensagem { get; }
    public string? Codigo { get; }

    private Resultado(bool sucesso, T? valor, string? mensagem, string? codigo)
    {
        Sucesso = sucesso;
        Valor = valor;
        Mensagem = mensagem;
        Codigo = codigo;
    }

    public static Resultado<T> Ok(T valor) => new(true, valor, null, null);

    public static Resultado<T> Falha(string mensagem, string codigo = "ERRO")
        => new(false, default, mensagem, codigo);
}