using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleTechAPI.Configurations
{
    public class ColetaMaterialConfiguration : IEntityTypeConfiguration<ColetaMaterial>
    {
        public void Configure(EntityTypeBuilder<ColetaMaterial> builder)
        {
            // Table name
            builder.ToTable("ColetaMateriais");

            // Composite primary key
            builder.HasKey(cm => new { cm.ColetaId, cm.MaterialId });

            // Properties configuration
            builder.Property(cm => cm.Quantidade)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            // Relationships
            builder.HasOne(cm => cm.Coleta)
                .WithMany(c => c.ColetaMateriais)
                .HasForeignKey(cm => cm.ColetaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(cm => cm.Material)
                .WithMany()
                .HasForeignKey(cm => cm.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(cm => cm.ColetaId);
            builder.HasIndex(cm => cm.MaterialId);
        }
    }
}
