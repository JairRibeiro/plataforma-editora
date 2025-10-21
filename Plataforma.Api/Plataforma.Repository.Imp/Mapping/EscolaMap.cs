using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plataforma.Entity.Entities;

namespace Plataforma.Repository.Imp.Mapping;

public class EscolaMap : IEntityTypeConfiguration<Escola>
{
    public void Configure(EntityTypeBuilder<Escola> builder)
    {
        builder.ToTable("Escola");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(a => a.Nome)
            .HasColumnName("Nome")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.CNPJ)
            .HasColumnName("CNPJ")
            .HasMaxLength(14)
            .IsRequired();

        builder.Property(a => a.Endereco)
            .HasColumnName("Endereco")
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(a => a.Telefone)
            .HasColumnName("Telefone")
            .HasMaxLength(20)
            .IsRequired(false);

        builder.Property(a => a.DataCadastro)
            .HasColumnName("DataCadastro")
            .IsRequired();

        // Relacionamento com Aluno
        builder.HasMany(e => e.Alunos)
               .WithOne(e => e.Escola)
               .HasForeignKey(e => e.EscolaId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
