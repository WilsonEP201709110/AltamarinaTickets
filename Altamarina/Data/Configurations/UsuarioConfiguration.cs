using Altamarina.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Altamarina.Data.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    { 
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("usuarios");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasColumnName("id");

            builder.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();

            builder.Property(x => x.RolId).HasColumnName("rol_id").IsRequired();

            builder.Property(x => x.Activo).HasColumnName("activo").HasDefaultValue(true);

            builder.Property(x => x.CreadoEn).HasColumnName("creado_en");

            builder.HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RolId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
