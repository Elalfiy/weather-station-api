using WeatherStationApi.Data;
using Microsoft.EntityFrameworkCore;

namespace WeatherStationApi.Repositories
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        protected readonly WeatherDbContext db;

        public GenericRepo(WeatherDbContext db)
        {
            this.db = db;
        }

        public async Task<List<T>> GetAllAsync() => await db.Set<T>().ToListAsync();

        public async Task<T?> GetByIdAsync(int id) => await db.Set<T>().FindAsync(id);

        public async Task AddAsync(T entity) => await db.Set<T>().AddAsync(entity);

        public void Remove(T entity) => db.Set<T>().Remove(entity);

        public async Task SaveAsync() => await db.SaveChangesAsync();
    }
}
