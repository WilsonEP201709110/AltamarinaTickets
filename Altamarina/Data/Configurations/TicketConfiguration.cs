using Altamarina.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Altamarina.Data.Configurations
{
    public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
    {

        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.ToTable("tickets");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasColumnName("id");

            builder.Property(x => x.Titulo).HasColumnName("titulo").HasMaxLength(100).IsRequired();

            builder.Property(x => x.Descripcion).HasColumnName("descripcion");

            builder.Property(x => x.Tipo).HasColumnName("tipo").HasMaxLength(15).IsRequired();

            builder.Property(x => x.Aplicacion).HasColumnName("aplicacion").HasMaxLength(100).IsRequired();

            builder.Property(x => x.Prioridad).HasColumnName("prioridad").IsRequired();

            builder.Property(x => x.Estado).HasColumnName("estado").HasMaxLength(15).IsRequired();

            builder.Property(x => x.CreadoEn).HasColumnName("creado_en");

            builder.Property(x => x.ActualizadoEn).HasColumnName("actualizado_en");

            builder.Property(x => x.CreadoPor).HasColumnName("creado_por");

            builder.Property(x => x.AsignadoA).HasColumnName("asignado_a");

            builder.HasOne(x => x.UsuarioCreador).WithMany().HasForeignKey(x => x.CreadoPor).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.UsuarioAsignado).WithMany().HasForeignKey(x => x.AsignadoA).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.Estado);

            builder.HasIndex(x => x.Aplicacion);

            builder.HasIndex(x => x.CreadoEn);

            builder.HasIndex(x => new
            {
                x.Estado,
                x.Aplicacion
            });
        }
    }
}
