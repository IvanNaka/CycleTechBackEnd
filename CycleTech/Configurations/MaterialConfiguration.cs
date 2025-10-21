using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleTechAPI.Configurations
{
    public class MaterialConfiguration : IEntityTypeConfiguration<Material>
    {
        public void Configure(EntityTypeBuilder<Material> builder)
        {
            // Table name
            builder.ToTable("Materiais");

            // Primary key
            builder.HasKey(m => m.Id);

            // Properties configuration
            builder.Property(m => m.Id)
                .ValueGeneratedOnAdd();

            builder.Property(m => m.Nome)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(m => m.Descricao)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(m => m.UnidadeMedida)
                .HasMaxLength(50)
                .IsRequired(false);

            // Indexes
            builder.HasIndex(m => m.Nome)
                .IsUnique();
        }
    }
}
