using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plataforma.Entity.Entities;

namespace Plataforma.Repository.Imp.Mapping;

public class ParcelaMap : IEntityTypeConfiguration<Parcela>
{
    public void Configure(EntityTypeBuilder<Parcela> builder)
    {
        builder.ToTable("Parcela");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("Id")
            .IsRequired();

        builder.Property(p => p.NumeroParcela)
            .HasColumnName("NumeroParcela")
            .IsRequired();

        builder.Property(p => p.Valor)
            .HasColumnName("Valor")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.DataVencimento)
            .HasColumnName("DataVencimento")
            .IsRequired();

        builder.Property(p => p.DataPagamento)
            .HasColumnName("DataPagamento")
            .IsRequired(false);

        builder.Property(p => p.Status)
            .HasColumnName("Status")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.Observacoes)
            .HasColumnName("Observacoes")
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(p => p.AlunoId)
            .HasColumnName("AlunoId")
            .IsRequired();

        // Relacionamento com Aluno
        builder.HasOne(p => p.Aluno)
            .WithMany(a => a.Parcelas)
            .HasForeignKey(p => p.AlunoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
