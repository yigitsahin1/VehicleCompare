using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Enums;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.BLL.Managers.Concretes
{
    public class SpecificationDefinitionManager
        : BaseManager<SpecificationDefinition>,
          ISpecificationDefinitionManager
    {
        private readonly ISpecificationDefinitionRepository _specificationDefinitionRepository;

        public SpecificationDefinitionManager(
            ISpecificationDefinitionRepository specificationDefinitionRepository)
            : base(specificationDefinitionRepository)
        {
            _specificationDefinitionRepository = specificationDefinitionRepository;
        }

        public override async Task<int> AddAsync(SpecificationDefinition entity)
        {
            Validate(entity);

            entity.Name = entity.Name.Trim();

            bool definitionExists =
                await _specificationDefinitionRepository.AnyAsync(
                    x => x.SpecificationCategoryId == entity.SpecificationCategoryId &&
                         x.Name.ToLower() == entity.Name.ToLower());

            if (definitionExists)
            {
                throw new InvalidOperationException(
                    "Bu kategori için aynı özellik tanımı daha önce eklenmiş.");
            }

            return await base.AddAsync(entity);
        }

        public override async Task<int> UpdateAsync(SpecificationDefinition entity)
        {
            Validate(entity);

            entity.Name = entity.Name.Trim();

            bool definitionExists =
                await _specificationDefinitionRepository.AnyAsync(
                    x => x.Id != entity.Id &&
                         x.SpecificationCategoryId == entity.SpecificationCategoryId &&
                         x.Name.ToLower() == entity.Name.ToLower());

            if (definitionExists)
            {
                throw new InvalidOperationException(
                    "Bu özellik tanımı aynı kategori altında başka bir kayıt tarafından kullanılıyor.");
            }

            return await base.UpdateAsync(entity);
        }

        private static void Validate(SpecificationDefinition entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Name))
            {
                throw new ArgumentException(
                    "Özellik tanımı adı boş bırakılamaz.");
            }

            if (entity.SpecificationCategoryId <= 0)
            {
                throw new ArgumentException(
                    "Özellik kategorisi seçilmelidir.");
            }

            if (entity.DisplayOrder < 0)
            {
                throw new ArgumentException(
                    "Görüntüleme sırası negatif olamaz.");
            }

            if (!Enum.IsDefined(typeof(SpecificationValueType), entity.ValueType))
            {
                throw new ArgumentException(
                    "Geçerli bir değer türü seçilmelidir.");
            }

            if (!Enum.IsDefined(typeof(ComparisonBehavior), entity.ComparisonBehavior))
            {
                throw new ArgumentException(
                    "Geçerli bir karşılaştırma davranışı seçilmelidir.");
            }
        }
    }
}