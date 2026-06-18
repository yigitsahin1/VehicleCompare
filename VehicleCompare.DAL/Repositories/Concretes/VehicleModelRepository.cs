using VehicleCompare.DAL.Contexts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.DAL.Repositories.Concretes
{
    public class VehicleModelRepository
        : BaseRepository<VehicleModel>, IVehicleModelRepository
    {
        public VehicleModelRepository(VehicleCompareContext context)
            : base(context)
        {
        }
    }
}