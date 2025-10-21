using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleTechAPI.Configurations
{
    public class PontoColetaConfiguration : IEntityTypeConfiguration<PontoColeta>
    {
        public void Configure(EntityTypeBuilder<PontoColeta> builder)
        {
            // Table name
            builder.ToTable("PontosColeta");

            // Primary key
            builder.HasKey(p => p.Id);

            // Properties configuration
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd();

            builder.Property(p => p.Nome)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(p => p.Endereco)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(p => p.AdministradorId)
                .IsRequired(false);

            builder.Property(p => p.Status)
                .IsRequired(false)
                .HasDefaultValue(true);

            // Relationships
            builder.HasOne(p => p.Administrador)
                .WithMany()
                .HasForeignKey(p => p.AdministradorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(p => p.AdministradorId);
            builder.HasIndex(p => p.Status);
            builder.HasIndex(p => p.Nome);
        }
    }
}
