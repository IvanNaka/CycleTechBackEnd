using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleTechAPI.Configurations
{
    public class ColetaConfiguration : IEntityTypeConfiguration<Coleta>
    {
        public void Configure(EntityTypeBuilder<Coleta> builder)
        {
            // Table name
            builder.ToTable("Coletas");

            // Primary key
            builder.HasKey(c => c.Id);

            // Properties configuration
            builder.Property(c => c.Id)
                .ValueGeneratedOnAdd();

            builder.Property(c => c.PontoColetaId)
                .IsRequired(false);

            builder.Property(c => c.OperadorId)
                .IsRequired(false);

            builder.Property(c => c.DataColeta)
                .HasColumnType("datetime2")
                .IsRequired(false);

            // Relationships
            builder.HasOne(c => c.PontoColeta)
                .WithMany()
                .HasForeignKey(c => c.PontoColetaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Operador)
                .WithMany()
                .HasForeignKey(c => c.OperadorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Many-to-many com dados adicionais via ColetaMaterial
            builder.HasMany(c => c.ListaMaterial)
                .WithMany()
                .UsingEntity<ColetaMaterial>(
                    j => j.HasOne(cm => cm.Material)
                          .WithMany()
                          .HasForeignKey(cm => cm.MaterialId),
                    j => j.HasOne(cm => cm.Coleta)
                          .WithMany(c => c.ColetaMateriais)
                          .HasForeignKey(cm => cm.ColetaId),
                    j =>
                    {
                        j.ToTable("ColetaMateriais");
                        j.HasKey(cm => new { cm.ColetaId, cm.MaterialId });
                        j.Property(cm => cm.Quantidade)
                         .HasColumnType("decimal(18,2)")
                         .IsRequired();
                    });

            // Indexes
            builder.HasIndex(c => c.PontoColetaId);
            builder.HasIndex(c => c.OperadorId);
            builder.HasIndex(c => c.DataColeta);
        }
    }
}

