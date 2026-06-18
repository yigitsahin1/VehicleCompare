using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.CONF.Configurations
{
    public class SpecificationDefinitionConfiguration
        : BaseConfiguration<SpecificationDefinition>
    {
        public override void Configure(
            EntityTypeBuilder<SpecificationDefinition> builder)
        {
            base.Configure(builder);

            builder.ToTable("OzellikTanimlari");

            builder.Property(x => x.Name)
                .HasColumnName("Ad")
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Description)
                .HasColumnName("Aciklama")
                .HasMaxLength(500);

            builder.Property(x => x.Unit)
                .HasColumnName("Birim")
                .HasMaxLength(50);

            builder.Property(x => x.DisplayOrder)
                .HasColumnName("GoruntulemeSirasi")
                .IsRequired();

            builder.Property(x => x.ValueType)
                .HasColumnName("DegerTuru")
                .IsRequired();

            builder.Property(x => x.ComparisonBehavior)
                .HasColumnName("KarsilastirmaDavranisi")
                .IsRequired();

            builder.Property(x => x.SpecificationCategoryId)
                .HasColumnName("OzellikKategorisiId");

            builder.HasOne(x => x.SpecificationCategory)
                .WithMany(x => x.SpecificationDefinitions)
                .HasForeignKey(x => x.SpecificationCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.SpecificationCategoryId,
                x.Name
            })
            .IsUnique();
        }
    }
}