using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleTechAPI.Configurations
{
    public class ComunidadeConfiguration : IEntityTypeConfiguration<Comunidade>
    {
        public void Configure(EntityTypeBuilder<Comunidade> builder)
        {
            // Table name
            builder.ToTable("Comunidades");

            // Primary key
            builder.HasKey(c => c.Id);

            // Properties configuration
            builder.Property(c => c.Id)
                .ValueGeneratedOnAdd();

            builder.Property(c => c.Tipo)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(c => c.Localizacao)
                .HasMaxLength(500)
                .IsRequired(false);

            // Relationships
            builder.HasMany(c => c.ListaUsuarios)
                .WithOne()
                .HasForeignKey("ComunidadeId")
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
