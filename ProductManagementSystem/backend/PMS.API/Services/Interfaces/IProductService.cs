using System.Collections.Generic;
using System.Threading.Tasks;
using PMS.API.Models.DTOs;

namespace PMS.API.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto?> GetByIdAsync(int id);
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto> CreateAsync(ProductCreateDto dto);
        Task<ProductDto?> UpdateAsync(int id, ProductUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<ProductDto>> SearchAsync(ProductSearchDto searchDto);
    }
}
