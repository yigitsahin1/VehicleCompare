using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.CONF.Configurations
{
    public class VehicleVersionConfiguration
        : BaseConfiguration<VehicleVersion>
    {
        public override void Configure(
            EntityTypeBuilder<VehicleVersion> builder)
        {
            base.Configure(builder);

            builder.ToTable("AracVersiyonlari");

            builder.Property(x => x.Name)
                .HasColumnName("Ad")
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.ModelYear)
                .HasColumnName("ModelYili")
                .IsRequired();

            builder.Property(x => x.ImageUrl)
                .HasColumnName("GorselUrl")
                .HasMaxLength(500);

            builder.Property(x => x.VehicleModelId)
                .HasColumnName("AracModeliId");

            builder.HasOne(x => x.VehicleModel)
                .WithMany(x => x.VehicleVersions)
                .HasForeignKey(x => x.VehicleModelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.VehicleModelId,
                x.ModelYear,
                x.Name
            })
            .IsUnique();
        }
    }
}