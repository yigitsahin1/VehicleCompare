using Microsoft.EntityFrameworkCore;
using VehicleCompare.CONF.Configurations;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.DAL.Contexts
{
    public class VehicleCompareContext : DbContext
    {
        public VehicleCompareContext(
            DbContextOptions<VehicleCompareContext> options)
            : base(options)
        {
        }

        public DbSet<VehicleType> VehicleTypes { get; set; } = null!;

        public DbSet<Brand> Brands { get; set; } = null!;

        public DbSet<VehicleModel> VehicleModels { get; set; } = null!;

        public DbSet<VehicleVersion> VehicleVersions { get; set; } = null!;

        public DbSet<SpecificationCategory> SpecificationCategories { get; set; } = null!;

        public DbSet<SpecificationDefinition> SpecificationDefinitions { get; set; } = null!;

        public DbSet<VehicleSpecificationValue> VehicleSpecificationValues { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(BrandConfiguration).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}