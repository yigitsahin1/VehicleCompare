using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.CONF.Configurations
{
    public abstract class BaseConfiguration<T> : IEntityTypeConfiguration<T>
        where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("Id");

            builder.Property(x => x.CreatedDate)
                .HasColumnName("OlusturmaTarihi")
                .IsRequired();

            builder.Property(x => x.UpdatedDate)
                .HasColumnName("GuncellemeTarihi");

            builder.Property(x => x.DeletedDate)
                .HasColumnName("SilinmeTarihi");

            builder.Property(x => x.Status)
                .HasColumnName("Durum")
                .IsRequired();
        }
    }
}