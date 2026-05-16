using Microsoft.EntityFrameworkCore;
using Resturant_MVC.Data;
using Resturant_MVC.Helper;
using Resturant_MVC.IRepository;
using Resturant_MVC.Models;

namespace Resturant_MVC.Repository
{
    public class RestaurantRepository<T> : IRestaurantRepository<T> where T : class
    {
        private ApplicationDbContext _context;
        private DbSet<T> _dbSet;
        public RestaurantRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async  Task<T> GetByIdAsync(int id, QueryOption<T> options)
        {
            IQueryable<T> query = _dbSet;
            if(options.HasWhere)
            {
                query = query.Where(options.Where);
            }
            if(options.HasOrderBy)
            {
                query = query.OrderBy(options.OrderBy);
            }
            foreach(string include in options.GetIncludes)
            {
                query = query.Include(include);
            }

            var key = _context.Model.FindEntityType(typeof(T)).FindPrimaryKey().Properties.FirstOrDefault();
            string keyName = key?.Name;
            if (keyName == null)
            {
                throw new Exception("Primary key not found for the entity.");
            }
            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e,keyName) == id);
        }

        public async Task<IEnumerable<T>> GetAllByIdAsync<TKey>(TKey id,string propertyName ,QueryOption<T> options)
        {
            IQueryable<T> query = _dbSet;
            if (options.HasWhere)
            {
                query = query.Where(options.Where);
            }
            if (options.HasOrderBy)
            {
                query = query.OrderBy(options.OrderBy);
            }
            foreach (string include in options.GetIncludes)
            {
                query = query.Include(include);
            }

            query = query.Where(e => EF.Property<TKey>(e, propertyName).Equals(id));
            return await query.ToListAsync() ;
        }

        public async Task UpdateAsync(T entity)
        {
           _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
