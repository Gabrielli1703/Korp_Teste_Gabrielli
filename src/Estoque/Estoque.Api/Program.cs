using Estoque.Api.Middleware;
using Estoque.Application.Services;
using Estoque.Domain.Repositories;
using Estoque.Infrastructure.Data;
using Estoque.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serviços ----------

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("EstoqueDb")
    ?? throw new InvalidOperationException("Connection string 'EstoqueDb' não configurada.");

builder.Services.AddDbContext<EstoqueDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();

// CORS liberado para o front-end Angular (ajustar origem em produção).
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

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AngularApp");
app.UseAuthorization();
app.MapControllers();

// Health check simples — útil para o Faturamento verificar disponibilidade do serviço
// e para demonstrar o cenário de falha no vídeo de apresentação.
app.MapGet("/health", () => Results.Ok(new { status = "ok", servico = "Estoque" }));

app.Run();