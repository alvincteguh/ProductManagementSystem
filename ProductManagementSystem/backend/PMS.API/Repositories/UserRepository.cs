using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PMS.API.Data;
using PMS.API.Models;
using PMS.API.Repositories.Interfaces;

namespace PMS.API.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<User?> GetByUserIdAsync(string userId) =>
            await DbSet.FirstOrDefaultAsync(u => u.UserId == userId);

        public async Task<bool> UserExistsAsync(string userId) =>
            await DbSet.AnyAsync(u => u.UserId == userId);
    }
}
