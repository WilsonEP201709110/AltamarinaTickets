using Altamarina.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Altamarina.Data.Configurations
{
    public class ComentarioConfiguration: IEntityTypeConfiguration<Comentario>
    {
        public void Configure(EntityTypeBuilder<Comentario> builder)
        {
            builder.ToTable("comentarios");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasColumnName("id");

            builder.Property(x => x.TicketId).HasColumnName("ticket_id").IsRequired();

            builder.Property(x => x.CreadoPor).HasColumnName("creado_por").IsRequired();

            builder.Property(x => x.ComentarioTexto).HasColumnName("comentario").IsRequired();

            builder.Property(x => x.CreadoEn).HasColumnName("creado_en");

            builder.HasOne(x => x.Ticket).WithMany(x => x.Comentarios).HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.CreadoPor).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.TicketId);

            builder.HasIndex(x => x.CreadoEn);
        }

    }
}
