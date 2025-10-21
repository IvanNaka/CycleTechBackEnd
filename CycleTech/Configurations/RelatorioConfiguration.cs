using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleTechAPI.Configurations
{
    public class RelatorioConfiguration : IEntityTypeConfiguration<Relatorio>
    {
        public void Configure(EntityTypeBuilder<Relatorio> builder)
        {
            // Table name
            builder.ToTable("Relatorios");

            // Primary key
            builder.HasKey(r => r.Id);

            // Properties configuration
            builder.Property(r => r.Id)
                .ValueGeneratedOnAdd();

            builder.Property(r => r.ComunidadeId)
                .IsRequired(false);

            builder.Property(r => r.MaterialId)
                .IsRequired(false);

            builder.Property(r => r.PontoColetaId)
                .IsRequired();

            builder.Property(r => r.DataGeracao)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(r => r.Titulo)
                .HasMaxLength(300)
                .IsRequired(false);

            builder.Property(r => r.Conteudo)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            // Relationships
            builder.HasOne(r => r.Comunidade)
                .WithMany()
                .HasForeignKey(r => r.ComunidadeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Material)
                .WithMany()
                .HasForeignKey(r => r.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.PontoColeta)
                .WithMany()
                .HasForeignKey(r => r.PontoColetaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(r => r.ListaColetas)
                .WithOne()
                .HasForeignKey("RelatorioId")
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(r => r.ComunidadeId);
            builder.HasIndex(r => r.MaterialId);
            builder.HasIndex(r => r.PontoColetaId);
            builder.HasIndex(r => r.DataGeracao);
        }
    }
}
