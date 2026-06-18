using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.CONF.Configurations
{
    public class VehicleModelConfiguration
        : BaseConfiguration<VehicleModel>
    {
        public override void Configure(
            EntityTypeBuilder<VehicleModel> builder)
        {
            base.Configure(builder);

            builder.ToTable("AracModelleri");

            builder.Property(x => x.Name)
                .HasColumnName("Ad")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.BrandId)
                .HasColumnName("MarkaId");

            builder.Property(x => x.VehicleTypeId)
                .HasColumnName("AracTuruId");

            builder.HasOne(x => x.Brand)
                .WithMany(x => x.VehicleModels)
                .HasForeignKey(x => x.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.VehicleType)
                .WithMany(x => x.VehicleModels)
                .HasForeignKey(x => x.VehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.BrandId,
                x.VehicleTypeId,
                x.Name
            })
            .IsUnique();
        }
    }
}