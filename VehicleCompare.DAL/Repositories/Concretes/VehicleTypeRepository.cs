using VehicleCompare.DAL.Contexts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.DAL.Repositories.Concretes
{
    public class VehicleTypeRepository
        : BaseRepository<VehicleType>, IVehicleTypeRepository
    {
        public VehicleTypeRepository(VehicleCompareContext context)
            : base(context)
        {
        }
    }
}