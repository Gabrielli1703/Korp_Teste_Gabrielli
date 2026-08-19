using Estoque.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Estoque.Infrastructure.Data.Configurations;

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Codigo)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.Codigo)
            .IsUnique();

        builder.Property(p => p.Descricao)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Saldo)
            .IsRequired();

        // MySQL não possui um tipo "rowversion" nativo como o SQL Server.
        // Usamos um campo controlado pelo próprio MySQL (ON UPDATE CURRENT_TIMESTAMP)
        // mapeado como token de concorrência otimista.
        builder.Property(p => p.RowVersion)
             .IsRowVersion();
    }
}