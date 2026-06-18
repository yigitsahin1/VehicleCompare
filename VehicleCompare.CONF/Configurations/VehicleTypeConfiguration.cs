using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.CONF.Configurations
{
    public class VehicleTypeConfiguration
        : BaseConfiguration<VehicleType>
    {
        public override void Configure(
            EntityTypeBuilder<VehicleType> builder)
        {
            base.Configure(builder);

            builder.ToTable("AracTurleri");

            builder.Property(x => x.Name)
                .HasColumnName("Ad")
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasColumnName("Aciklama")
                .HasMaxLength(250);

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}