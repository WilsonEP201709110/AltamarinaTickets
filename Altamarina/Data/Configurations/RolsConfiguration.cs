using Altamarina.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Altamarina.Data.Configurations
{
    public class RolsConfiguration : IEntityTypeConfiguration<Rols>
    {
        public void Configure(EntityTypeBuilder<Rols> builder)
        {
            builder.ToTable("roles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasColumnName("id");

            builder.Property(x => x.Rol).HasColumnName("rol").HasMaxLength(100).IsRequired();

            builder.HasMany(x => x.Users).WithOne(x => x.Role).HasForeignKey(x => x.RolId);

        }
    }
}
