using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.BLL.Managers.Concretes
{
    public class VehicleSpecificationValueManager
        : BaseManager<VehicleSpecificationValue>,
          IVehicleSpecificationValueManager
    {
        private readonly IVehicleSpecificationValueRepository _vehicleSpecificationValueRepository;

        public VehicleSpecificationValueManager(
            IVehicleSpecificationValueRepository vehicleSpecificationValueRepository)
            : base(vehicleSpecificationValueRepository)
        {
            _vehicleSpecificationValueRepository =
                vehicleSpecificationValueRepository;
        }

        public override async Task<int> AddAsync(
            VehicleSpecificationValue entity)
        {
            Validate(entity);

            bool valueExists =
                await _vehicleSpecificationValueRepository.AnyAsync(
                    x => x.VehicleVersionId == entity.VehicleVersionId &&
                         x.SpecificationDefinitionId ==
                         entity.SpecificationDefinitionId);

            if (valueExists)
            {
                throw new InvalidOperationException(
                    "Bu araç versiyonu için aynı özellik değeri daha önce eklenmiş.");
            }

            return await base.AddAsync(entity);
        }

        public override async Task<int> UpdateAsync(
            VehicleSpecificationValue entity)
        {
            Validate(entity);

            bool valueExists =
                await _vehicleSpecificationValueRepository.AnyAsync(
                    x => x.Id != entity.Id &&
                         x.VehicleVersionId == entity.VehicleVersionId &&
                         x.SpecificationDefinitionId ==
                         entity.SpecificationDefinitionId);

            if (valueExists)
            {
                throw new InvalidOperationException(
                    "Bu özellik değeri aynı araç versiyonu altında başka bir kayıt tarafından kullanılıyor.");
            }

            return await base.UpdateAsync(entity);
        }

        private static void Validate(
            VehicleSpecificationValue entity)
        {
            if (entity.VehicleVersionId <= 0)
            {
                throw new ArgumentException(
                    "Araç versiyonu seçilmelidir.");
            }

            if (entity.SpecificationDefinitionId <= 0)
            {
                throw new ArgumentException(
                    "Özellik tanımı seçilmelidir.");
            }

            bool hasTextValue =
                !string.IsNullOrWhiteSpace(entity.TextValue);

            bool hasNumericValue =
                entity.NumericValue.HasValue;

            bool hasBooleanValue =
                entity.BooleanValue.HasValue;

            if (!hasTextValue && !hasNumericValue && !hasBooleanValue)
            {
                throw new ArgumentException(
                    "En az bir değer girilmelidir.");
            }
        }
    }
}