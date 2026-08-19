using Faturamento.Application.Services;
using Faturamento.Domain.Repositories;
using Faturamento.Infrastructure.ApiClients;
using Faturamento.Infrastructure.Data;
using Faturamento.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serviços ----------

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("FaturamentoDb")
    ?? throw new InvalidOperationException("Connection string 'FaturamentoDb' não configurada.");

builder.Services.AddDbContext<FaturamentoDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<INotaFiscalRepository, NotaFiscalRepository>();
builder.Services.AddScoped<INotaFiscalService, NotaFiscalService>();

// Cliente HTTP para comunicação com o microsserviço de Estoque.
var estoqueApiBaseUrl = builder.Configuration["EstoqueApi:BaseUrl"]
    ?? throw new InvalidOperationException("Configuração 'EstoqueApi:BaseUrl' não definida.");

builder.Services.AddHttpClient<IEstoqueApiClient, EstoqueApiClient>(client =>
{
    client.BaseAddress = new Uri(estoqueApiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

// CORS liberado para o front-end Angular.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ---------- Pipeline ----------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AngularApp");
app.UseAuthorization();
app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "ok", servico = "Faturamento" }));

app.Run();