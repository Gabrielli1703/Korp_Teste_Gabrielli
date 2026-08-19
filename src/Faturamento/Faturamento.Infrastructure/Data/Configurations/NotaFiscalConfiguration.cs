using Faturamento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Faturamento.Infrastructure.Data.Configurations;

public class NotaFiscalConfiguration : IEntityTypeConfiguration<NotaFiscal>
{
    public void Configure(EntityTypeBuilder<NotaFiscal> builder)
    {
        builder.ToTable("NotasFiscais");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Numero)
            .IsRequired();

        builder.HasIndex(n => n.Numero)
            .IsUnique();

        builder.Property(n => n.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(n => n.DataCriacao)
            .IsRequired();

        builder.Metadata
            .FindNavigation(nameof(NotaFiscal.Itens))!
            .SetPropertyAccessMode(Microsoft.EntityFrameworkCore.PropertyAccessMode.Field);

        builder.HasMany(n => n.Itens)
            .WithOne()
            .HasForeignKey("NotaFiscalId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}

        