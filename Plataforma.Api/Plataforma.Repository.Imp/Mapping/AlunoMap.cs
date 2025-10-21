using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plataforma.Entity.Entities;

namespace Plataforma.Repository.Imp.Mapping;

public class AlunoMap : IEntityTypeConfiguration<Aluno>
{
    public void Configure(EntityTypeBuilder<Aluno> builder)
    {
        builder.ToTable("Aluno");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("Id")
            .IsRequired();

        builder.Property(a => a.Nome)
            .HasColumnName("Nome")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.CPF)
            .HasColumnName("CPF")
            .HasMaxLength(11)
            .IsRequired();

        builder.Property(a => a.Email)
            .HasColumnName("Email")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.Telefone)
            .HasColumnName("Telefone")
            .HasMaxLength(20)
            .IsRequired(false);

        builder.Property(a => a.DataNascimento)
            .HasColumnName("DataNascimento")
            .IsRequired();

        builder.Property(a => a.DataMatricula)
            .HasColumnName("DataMatricula")
            .IsRequired();

        builder.Property(a => a.EscolaId)
            .HasColumnName("EscolaId")
            .IsRequired();

        // Relacionamento com Escola
        builder.HasOne(a => a.Escola)
            .WithMany(e => e.Alunos)
            .HasForeignKey(a => a.EscolaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento com Parcelas
        builder.HasMany(a => a.Parcelas)
            .WithOne(p => p.Aluno)
            .HasForeignKey(p => p.AlunoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
