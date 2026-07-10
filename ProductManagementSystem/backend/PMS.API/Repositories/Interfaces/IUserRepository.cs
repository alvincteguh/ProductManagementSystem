using System.Threading.Tasks;
using PMS.API.Models;

namespace PMS.API.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUserIdAsync(string userId);
        Task<bool> UserExistsAsync(string userId);
    }
}
