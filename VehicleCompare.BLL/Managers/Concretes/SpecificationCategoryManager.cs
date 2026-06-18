using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.BLL.Managers.Concretes
{
    public class SpecificationCategoryManager
        : BaseManager<SpecificationCategory>,
          ISpecificationCategoryManager
    {
        private readonly ISpecificationCategoryRepository _specificationCategoryRepository;

        public SpecificationCategoryManager(
            ISpecificationCategoryRepository specificationCategoryRepository)
            : base(specificationCategoryRepository)
        {
            _specificationCategoryRepository = specificationCategoryRepository;
        }

        public override async Task<int> AddAsync(SpecificationCategory entity)
        {
            Validate(entity);

            entity.Name = entity.Name.Trim();

            bool categoryExists =
                await _specificationCategoryRepository.AnyAsync(
                    x => x.VehicleTypeId == entity.VehicleTypeId &&
                         x.Name.ToLower() == entity.Name.ToLower());

            if (categoryExists)
            {
                throw new InvalidOperationException(
                    "Bu araç türü için aynı özellik kategorisi daha önce eklenmiş.");
            }

            return await base.AddAsync(entity);
        }

        public override async Task<int> UpdateAsync(SpecificationCategory entity)
        {
            Validate(entity);

            entity.Name = entity.Name.Trim();

            bool categoryExists =
                await _specificationCategoryRepository.AnyAsync(
                    x => x.Id != entity.Id &&
                         x.VehicleTypeId == entity.VehicleTypeId &&
                         x.Name.ToLower() == entity.Name.ToLower());

            if (categoryExists)
            {
                throw new InvalidOperationException(
                    "Bu özellik kategorisi aynı araç türü altında başka bir kayıt tarafından kullanılıyor.");
            }

            return await base.UpdateAsync(entity);
        }

        private static void Validate(SpecificationCategory entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Name))
            {
                throw new ArgumentException(
                    "Özellik kategorisi adı boş bırakılamaz.");
            }

            if (entity.VehicleTypeId <= 0)
            {
                throw new ArgumentException(
                    "Araç türü seçilmelidir.");
            }

            if (entity.DisplayOrder < 0)
            {
                throw new ArgumentException(
                    "Görüntüleme sırası negatif olamaz.");
            }
        }
    }
}