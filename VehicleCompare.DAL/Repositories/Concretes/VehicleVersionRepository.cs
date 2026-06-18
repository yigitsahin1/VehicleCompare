using VehicleCompare.DAL.Contexts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.DAL.Repositories.Concretes
{
    public class VehicleVersionRepository
        : BaseRepository<VehicleVersion>, IVehicleVersionRepository
    {
        public VehicleVersionRepository(VehicleCompareContext context)
            : base(context)
        {
        }
    }
}