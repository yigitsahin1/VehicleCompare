using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.BLL.Managers.Concretes
{
    public class VehicleTypeManager
        : BaseManager<VehicleType>, IVehicleTypeManager
    {
        private readonly IVehicleTypeRepository _vehicleTypeRepository;

        public VehicleTypeManager(
            IVehicleTypeRepository vehicleTypeRepository)
            : base(vehicleTypeRepository)
        {
            _vehicleTypeRepository = vehicleTypeRepository;
        }

        public override async Task<int> AddAsync(VehicleType entity)
        {
            ValidateName(entity.Name);

            entity.Name = entity.Name.Trim();

            bool vehicleTypeExists =
                await _vehicleTypeRepository.AnyAsync(
                    x => x.Name.ToLower() == entity.Name.ToLower());

            if (vehicleTypeExists)
            {
                throw new InvalidOperationException(
                    "Bu araç türü daha önce eklenmiş.");
            }

            return await base.AddAsync(entity);
        }

        public override async Task<int> UpdateAsync(VehicleType entity)
        {
            ValidateName(entity.Name);

            entity.Name = entity.Name.Trim();

            bool vehicleTypeExists =
                await _vehicleTypeRepository.AnyAsync(
                    x => x.Id != entity.Id &&
                         x.Name.ToLower() == entity.Name.ToLower());

            if (vehicleTypeExists)
            {
                throw new InvalidOperationException(
                    "Bu araç türü adı başka bir kayıt tarafından kullanılıyor.");
            }

            return await base.UpdateAsync(entity);
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Araç türü adı boş bırakılamaz.");
            }
        }
    }
}