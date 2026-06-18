using VehicleCompare.DAL.Contexts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.DAL.Repositories.Concretes
{
    public class BrandRepository
        : BaseRepository<Brand>, IBrandRepository
    {
        public BrandRepository(VehicleCompareContext context)
            : base(context)
        {
        }
    }
}