namespace Estoque.Application.DTOs;

public record CriarProdutoRequest(string Codigo, string Descricao, int SaldoInicial);

public record AtualizarSaldoRequest(int Quantidade);

public record ProdutoResponse(int Id, string Codigo, string Descricao, int Saldo);

/// <summary>
/// Resultado padronizado de operações de negócio (Result Pattern),
/// evitando o uso de exceções para fluxo de controle esperado (ex: saldo insuficiente).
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