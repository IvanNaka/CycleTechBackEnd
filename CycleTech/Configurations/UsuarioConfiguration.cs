using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleTechAPI.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            // Table name
            builder.ToTable("Usuarios");

            // Primary key
            builder.HasKey(u => u.Id);

            // Properties configuration
            builder.Property(u => u.Id)
                .ValueGeneratedOnAdd();

            builder.Property(u => u.Email)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(u => u.Senha)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(u => u.Nome)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(u => u.Status)
                .IsRequired();

        }
    }
}
