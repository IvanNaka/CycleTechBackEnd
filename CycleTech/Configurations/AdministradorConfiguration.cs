using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleTechAPI.Configurations
{
    public class AdministradorConfiguration : IEntityTypeConfiguration<Administrador>
    {
        public void Configure(EntityTypeBuilder<Administrador> builder)
        {
            // Table name
            builder.ToTable("Administradores");

            // Primary key
            builder.HasKey(a => a.Id);

            // Properties configuration
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd();

            builder.Property(a => a.Cargo)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(a => a.Dominio)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(a => a.UsuarioId)
                .IsRequired(false);

            // Relationships
            builder.HasOne(a => a.Usuario)
                .WithMany()
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(a => a.UsuarioId);
        }
    }
}
