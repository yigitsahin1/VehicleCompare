using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.CONF.Configurations
{
    public class VehicleSpecificationValueConfiguration
        : BaseConfiguration<VehicleSpecificationValue>
    {
        public override void Configure(
            EntityTypeBuilder<VehicleSpecificationValue> builder)
        {
            base.Configure(builder);

            builder.ToTable("AracOzellikDegerleri");

            builder.Property(x => x.TextValue)
                .HasColumnName("MetinDegeri")
                .HasMaxLength(1000);

            builder.Property(x => x.NumericValue)
                .HasColumnName("SayisalDeger")
                .HasColumnType("decimal(18,4)");

            builder.Property(x => x.BooleanValue)
                .HasColumnName("MantiksalDeger");

            builder.Property(x => x.VehicleVersionId)
                .HasColumnName("AracVersiyonuId");

            builder.Property(x => x.SpecificationDefinitionId)
                .HasColumnName("OzellikTanimiId");

            builder.HasOne(x => x.VehicleVersion)
                .WithMany(x => x.VehicleSpecificationValues)
                .HasForeignKey(x => x.VehicleVersionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SpecificationDefinition)
                .WithMany(x => x.VehicleSpecificationValues)
                .HasForeignKey(x => x.SpecificationDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.VehicleVersionId,
                x.SpecificationDefinitionId
            })
            .IsUnique();
        }
    }
}