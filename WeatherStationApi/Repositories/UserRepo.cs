using WeatherStationApi.Data;
using WeatherStationApi.Models;
using Microsoft.EntityFrameworkCore;

namespace WeatherStationApi.Repositories
{
    public interface IUserRepo : IGenericRepo<AppUser>
    {
        Task<AppUser?> GetByEmailAsync(string email);
    }

    public class UserRepo : GenericRepo<AppUser>, IUserRepo
    {
        public UserRepo(WeatherDbContext db) : base(db) { }

        public async Task<AppUser?> GetByEmailAsync(string email) =>
            await db.Users.FirstOrDefaultAsync(u => u.Email == email.Trim().ToLower());
    }
}
