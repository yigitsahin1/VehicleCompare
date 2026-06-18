using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.CONF.Configurations
{
    public class SpecificationCategoryConfiguration
        : BaseConfiguration<SpecificationCategory>
    {
        public override void Configure(
            EntityTypeBuilder<SpecificationCategory> builder)
        {
            base.Configure(builder);

            builder.ToTable("OzellikKategorileri");

            builder.Property(x => x.Name)
                .HasColumnName("Ad")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.DisplayOrder)
                .HasColumnName("GoruntulemeSirasi")
                .IsRequired();

            builder.Property(x => x.VehicleTypeId)
                .HasColumnName("AracTuruId");

            builder.HasOne(x => x.VehicleType)
                .WithMany(x => x.SpecificationCategories)
                .HasForeignKey(x => x.VehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.VehicleTypeId,
                x.Name
            })
            .IsUnique();
        }
    }
}