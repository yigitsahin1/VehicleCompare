using VehicleCompare.DAL.Contexts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.DAL.Repositories.Concretes
{
    public class VehicleSpecificationValueRepository
        : BaseRepository<VehicleSpecificationValue>,
          IVehicleSpecificationValueRepository
    {
        public VehicleSpecificationValueRepository(
            VehicleCompareContext context)
            : base(context)
        {
        }
    }
}