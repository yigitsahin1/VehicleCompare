using System.Linq.Expressions;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.BLL.Managers.Concretes
{
    public class BaseManager<T> : IManager<T>
        where T : BaseEntity
    {
        protected readonly IRepository<T> _repository;

        public BaseManager(IRepository<T> repository)
        {
            _repository = repository;
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public virtual async Task<List<T>> WhereAsync(
            Expression<Func<T, bool>> predicate)
        {
            return await _repository.WhereAsync(predicate);
        }

        public virtual async Task<bool> AnyAsync(
            Expression<Func<T, bool>> predicate)
        {
            return await _repository.AnyAsync(predicate);
        }

        public virtual async Task<int> AddAsync(T entity)
        {
            await _repository.AddAsync(entity);

            return await _repository.SaveChangesAsync();
        }

        public virtual async Task<int> UpdateAsync(T entity)
        {
            _repository.Update(entity);

            return await _repository.SaveChangesAsync();
        }

        public virtual async Task<int> DeleteAsync(T entity)
        {
            _repository.Delete(entity);

            return await _repository.SaveChangesAsync();
        }
    }
}