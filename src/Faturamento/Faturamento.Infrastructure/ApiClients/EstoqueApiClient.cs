using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Faturamento.Application.Services;

namespace Faturamento.Infrastructure.ApiClients;

public class EstoqueApiClient : IEstoqueApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<EstoqueApiClient> _logger;

    public EstoqueApiClient(HttpClient httpClient, ILogger<EstoqueApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<(bool Sucesso, string? MensagemErro)> BaixarSaldoAsync(int produtoId, int quantidade, CancellationToken ct = default)
        => await EnviarAtualizacaoSaldoAsync($"api/produtos/{produtoId}/baixar-saldo", quantidade, ct);

    public async Task<(bool Sucesso, string? MensagemErro)> RepassarSaldoAsync(int produtoId, int quantidade, CancellationToken ct = default)
        => await EnviarAtualizacaoSaldoAsync($"api/produtos/{produtoId}/repassar-saldo", quantidade, ct);

    private async Task<(bool Sucesso, string? MensagemErro)> EnviarAtualizacaoSaldoAsync(string endpoint, int quantidade, CancellationToken ct)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, new { Quantidade = quantidade }, ct);

            if (response.IsSuccessStatusCode)
                return (true, null);

            var corpo = await response.Content.ReadAsStringAsync(ct);
            _logger.LogWarning(
                "Estoque respondeu com falha ({StatusCode}) em {Endpoint}: {Corpo}",
                response.StatusCode, endpoint, corpo);

            return (false, $"Estoque retornou erro ({(int)response.StatusCode}): {corpo}");
        }
        catch (HttpRequestException ex)
        {
            // Cenário de Tratamento de Falhas: Estoque fora do ar, DNS falhou, conexão recusada, etc.
            _logger.LogError(ex, "Falha de comunicação HTTP ao chamar {Endpoint} no serviço de Estoque.", endpoint);
            return (false, "Não foi possível se comunicar com o serviço de Estoque. Tente novamente mais tarde.");
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            // Timeout da requisição (diferente de cancelamento pelo usuário).
            _logger.LogError(ex, "Timeout ao chamar {Endpoint} no serviço de Estoque.", endpoint);
            return (false, "O serviço de Estoque demorou demais para responder. Tente novamente mais tarde.");
        }
    }
}