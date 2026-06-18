using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.CONF.Configurations
{
    public class BrandConfiguration
        : BaseConfiguration<Brand>
    {
        public override void Configure(
            EntityTypeBuilder<Brand> builder)
        {
            base.Configure(builder);

            builder.ToTable("Markalar");

            builder.Property(x => x.Name)
                .HasColumnName("Ad")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.LogoUrl)
                .HasColumnName("LogoUrl")
                .HasMaxLength(500);

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}