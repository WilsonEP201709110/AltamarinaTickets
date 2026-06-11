using Altamarina.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace Altamarina.Data
{
    public class AltDbContext : DbContext
    {
        public AltDbContext(
            DbContextOptions<AltDbContext> options)
            : base(options)
        {
        }

        public DbSet<Rols> Roles => Set<Rols>();

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        public DbSet<Ticket> Tickets => Set<Ticket>();

        public DbSet<Comentario> Comentarios => Set<Comentario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AltDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
