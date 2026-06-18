using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.BLL.Managers.Concretes
{
    public class VehicleModelManager
        : BaseManager<VehicleModel>, IVehicleModelManager
    {
        private readonly IVehicleModelRepository _vehicleModelRepository;

        public VehicleModelManager(
            IVehicleModelRepository vehicleModelRepository)
            : base(vehicleModelRepository)
        {
            _vehicleModelRepository = vehicleModelRepository;
        }

        public override async Task<int> AddAsync(VehicleModel entity)
        {
            Validate(entity);

            entity.Name = entity.Name.Trim();

            bool modelExists = await _vehicleModelRepository.AnyAsync(
                x => x.BrandId == entity.BrandId &&
                     x.VehicleTypeId == entity.VehicleTypeId &&
                     x.Name.ToLower() == entity.Name.ToLower());

            if (modelExists)
            {
                throw new InvalidOperationException(
                    "Bu marka ve araç türü için aynı model daha önce eklenmiş.");
            }

            return await base.AddAsync(entity);
        }

        public override async Task<int> UpdateAsync(VehicleModel entity)
        {
            Validate(entity);

            entity.Name = entity.Name.Trim();

            bool modelExists = await _vehicleModelRepository.AnyAsync(
                x => x.Id != entity.Id &&
                     x.BrandId == entity.BrandId &&
                     x.VehicleTypeId == entity.VehicleTypeId &&
                     x.Name.ToLower() == entity.Name.ToLower());

            if (modelExists)
            {
                throw new InvalidOperationException(
                    "Bu model adı aynı marka ve araç türü altında başka bir kayıt tarafından kullanılıyor.");
            }

            return await base.UpdateAsync(entity);
        }

        private static void Validate(VehicleModel entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Name))
            {
                throw new ArgumentException(
                    "Araç modeli adı boş bırakılamaz.");
            }

            if (entity.BrandId <= 0)
            {
                throw new ArgumentException(
                    "Marka seçilmelidir.");
            }

            if (entity.VehicleTypeId <= 0)
            {
                throw new ArgumentException(
                    "Araç türü seçilmelidir.");
            }
        }
    }
}