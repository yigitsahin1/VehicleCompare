using VehicleCompare.DAL.Contexts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.DAL.Repositories.Concretes
{
    public class SpecificationCategoryRepository
        : BaseRepository<SpecificationCategory>,
          ISpecificationCategoryRepository
    {
        public SpecificationCategoryRepository(
            VehicleCompareContext context)
            : base(context)
        {
        }
    }
}