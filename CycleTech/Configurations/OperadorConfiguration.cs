using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleTechAPI.Configurations
{
    public class OperadorConfiguration : IEntityTypeConfiguration<Operador>
    {
        public void Configure(EntityTypeBuilder<Operador> builder)
        {
            // Table name
            builder.ToTable("Operadores");

            // Primary key
            builder.HasKey(o => o.Id);

            // Properties configuration
            builder.Property(o => o.Id)
                .ValueGeneratedOnAdd();

            builder.Property(o => o.Empresa)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(o => o.Equipe)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(o => o.UsuarioId)
                .IsRequired(false);

            // Relationships
            builder.HasOne(o => o.Usuario)
                .WithMany()
                .HasForeignKey(o => o.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(o => o.UsuarioId);
            builder.HasIndex(o => o.Empresa);
        }
    }
}
