using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.BLL.Managers.Concretes
{
    public class VehicleVersionManager
        : BaseManager<VehicleVersion>, IVehicleVersionManager
    {
        private readonly IVehicleVersionRepository _vehicleVersionRepository;

        public VehicleVersionManager(
            IVehicleVersionRepository vehicleVersionRepository)
            : base(vehicleVersionRepository)
        {
            _vehicleVersionRepository = vehicleVersionRepository;
        }

        public override async Task<int> AddAsync(VehicleVersion entity)
        {
            Validate(entity);

            entity.Name = entity.Name.Trim();

            bool versionExists =
                await _vehicleVersionRepository.AnyAsync(
                    x => x.VehicleModelId == entity.VehicleModelId &&
                         x.ModelYear == entity.ModelYear &&
                         x.Name.ToLower() == entity.Name.ToLower());

            if (versionExists)
            {
                throw new InvalidOperationException(
                    "Bu araç modeli için aynı yıl ve aynı versiyon daha önce eklenmiş.");
            }

            return await base.AddAsync(entity);
        }

        public override async Task<int> UpdateAsync(VehicleVersion entity)
        {
            Validate(entity);

            entity.Name = entity.Name.Trim();

            bool versionExists =
                await _vehicleVersionRepository.AnyAsync(
                    x => x.Id != entity.Id &&
                         x.VehicleModelId == entity.VehicleModelId &&
                         x.ModelYear == entity.ModelYear &&
                         x.Name.ToLower() == entity.Name.ToLower());

            if (versionExists)
            {
                throw new InvalidOperationException(
                    "Bu versiyon aynı araç modeli ve yıl altında başka bir kayıt tarafından kullanılıyor.");
            }

            return await base.UpdateAsync(entity);
        }

        private static void Validate(VehicleVersion entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Name))
            {
                throw new ArgumentException(
                    "Araç versiyon adı boş bırakılamaz.");
            }

            if (entity.VehicleModelId <= 0)
            {
                throw new ArgumentException(
                    "Araç modeli seçilmelidir.");
            }

            if (entity.ModelYear < 1950 || entity.ModelYear > DateTime.Now.Year + 1)
            {
                throw new ArgumentException(
                    "Geçerli bir model yılı girilmelidir.");
            }
        }
    }
}