using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PMS.API.Models;
using PMS.API.Models.DTOs;
using PMS.API.Repositories.Interfaces;
using PMS.API.Services.Interfaces;

namespace PMS.API.Services
{
    public class ProductNotFoundException : Exception
    {
        public ProductNotFoundException(int id) : base($"Product with id {id} was not found.") { }
    }

    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;

        public ProductService(
            IProductRepository productRepository,
            ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {

            var product = await _productRepository.GetByIdAsync(id);
            if (product is null) return null;

            var dto = MapToDto(product);
            return dto;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {

            var products = await _productRepository.GetAllAsync();
            var dtos = products.Select(MapToDto).ToList();

            return dtos;
        }

        public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CreatedAt = DateTime.UtcNow
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            _logger.LogInformation("Product created: {ProductId} - {Name}", product.Id, product.Name);

            return MapToDto(product);
        }

        public async Task<ProductDto?> UpdateAsync(int id, ProductUpdateDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
            {
                _logger.LogWarning("Attempted to update non-existent product {ProductId}", id);
                return null;
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;

            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();

            _logger.LogInformation("Product updated: {ProductId}", id);

            return MapToDto(product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
            {
                _logger.LogWarning("Attempted to delete non-existent product {ProductId}", id);
                return false;
            }

            _productRepository.Remove(product);
            await _productRepository.SaveChangesAsync();

            _logger.LogInformation("Product deleted: {ProductId}", id);

            return true;
        }

        public async Task<PagedResult<ProductDto>> SearchAsync(ProductSearchDto searchDto)
        {
            var page = searchDto.Page < 1 ? 1 : searchDto.Page;
            var pageSize = searchDto.PageSize is < 1 or > 100 ? 20 : searchDto.PageSize;

            var (items, totalCount) = await _productRepository.SearchAsync(
                searchDto.Name, searchDto.MinPrice, searchDto.MaxPrice, page, pageSize);

            var result = new PagedResult<ProductDto>
            {
                Items = items.Select(MapToDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };

            return result;
        }

        private static ProductDto MapToDto(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            CreatedAt = p.CreatedAt
        };
    }
}
