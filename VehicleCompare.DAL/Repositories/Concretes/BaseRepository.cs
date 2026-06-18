using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using VehicleCompare.DAL.Contexts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Enums;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.DAL.Repositories.Concretes
{
    public class BaseRepository<T> : IRepository<T>
        where T : BaseEntity
    {
        protected readonly VehicleCompareContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(VehicleCompareContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.Status != DataStatus.Deleted)
                .ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.Status != DataStatus.Deleted);
        }

        public async Task<List<T>> WhereAsync(
            Expression<Func<T, bool>> predicate)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.Status != DataStatus.Deleted)
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<bool> AnyAsync(
            Expression<Func<T, bool>> predicate)
        {
            return await _dbSet
                .Where(x => x.Status != DataStatus.Deleted)
                .AnyAsync(predicate);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            entity.UpdatedDate = DateTime.Now;
            entity.Status = DataStatus.Updated;

            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            entity.DeletedDate = DateTime.Now;
            entity.Status = DataStatus.Deleted;

            _dbSet.Update(entity);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}