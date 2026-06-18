using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.BLL.Managers.Concretes
{
    public class BrandManager
        : BaseManager<Brand>, IBrandManager
    {
        private readonly IBrandRepository _brandRepository;

        public BrandManager(IBrandRepository brandRepository)
            : base(brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public override async Task<int> AddAsync(Brand entity)
        {
            ValidateName(entity.Name);

            entity.Name = entity.Name.Trim();

            bool brandExists = await _brandRepository.AnyAsync(
                x => x.Name.ToLower() == entity.Name.ToLower());

            if (brandExists)
            {
                throw new InvalidOperationException(
                    "Bu marka daha önce eklenmiş.");
            }

            return await base.AddAsync(entity);
        }

        public override async Task<int> UpdateAsync(Brand entity)
        {
            ValidateName(entity.Name);

            entity.Name = entity.Name.Trim();

            bool brandExists = await _brandRepository.AnyAsync(
                x => x.Id != entity.Id &&
                     x.Name.ToLower() == entity.Name.ToLower());

            if (brandExists)
            {
                throw new InvalidOperationException(
                    "Bu marka adı başka bir kayıt tarafından kullanılıyor.");
            }

            return await base.UpdateAsync(entity);
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Marka adı boş bırakılamaz.");
            }
        }
    }
}