using System.Collections.Generic;
using System.Threading.Tasks;
using PMS.API.Models;

namespace PMS.API.Repositories.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<(IEnumerable<Product> Items, int TotalCount)> SearchAsync(
            string? name, decimal? minPrice, decimal? maxPrice, int page, int pageSize);
    }
}
