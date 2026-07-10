using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using PMS.API.Models;
using PMS.API.Models.DTOs;
using PMS.API.Repositories.Interfaces;
using PMS.API.Services;
using PMS.API.Services.Interfaces;
using Xunit;

namespace PMS.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repoMock = new();
        private readonly Mock<ILogger<ProductService>> _loggerMock = new();
        private readonly ProductService _sut;

        public ProductServiceTests()
        {

            _sut = new ProductService(_repoMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenProductDoesNotExist()
        {
            _repoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

            var result = await _sut.GetByIdAsync(999);

            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateAsync_ReturnsNull_WhenProductNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync((Product?)null);

            var result = await _sut.UpdateAsync(5, new ProductUpdateDto { Name = "X", Description = "Y", Price = 1m });

            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateAsync_UpdatesFields_WhenProductExists()
        {
            var product = new Product { Id = 3, Name = "Old", Description = "OldDesc", Price = 5m };
            _repoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(product);

            var result = await _sut.UpdateAsync(3, new ProductUpdateDto { Name = "Updated", Description = "NewDesc", Price = 50m });

            result.Should().NotBeNull();
            result!.Name.Should().Be("Updated");
            result.Price.Should().Be(50m);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalse_WhenProductNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Product?)null);

            var result = await _sut.DeleteAsync(7);

            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteAsync_ReturnsTrue_WhenProductExists()
        {
            var product = new Product { Id = 8, Name = "ToDelete", Description = "d", Price = 5m };
            _repoMock.Setup(r => r.GetByIdAsync(8)).ReturnsAsync(product);

            var result = await _sut.DeleteAsync(8);

            result.Should().BeTrue();
            _repoMock.Verify(r => r.Remove(product), Times.Once);
        }

        [Fact]
        public async Task SearchAsync_ReturnsPagedResult_FromRepository()
        {
            var products = new List<Product>
            {
                new() { Id = 1, Name = "A", Description = "d", Price = 10m },
                new() { Id = 2, Name = "B", Description = "d", Price = 20m }
            };
            _repoMock.Setup(r => r.SearchAsync(null, null, null, 1, 20)).ReturnsAsync((products, 2));

            var result = await _sut.SearchAsync(new ProductSearchDto { Page = 1, PageSize = 20 });

            result.TotalCount.Should().Be(2);
            result.Items.Should().HaveCount(2);
        }

        [Fact]
        public async Task SearchAsync_NormalizesInvalidPaging()
        {
            _repoMock.Setup(r => r.SearchAsync(null, null, null, 1, 20))
                .ReturnsAsync((new List<Product>(), 0));

            var result = await _sut.SearchAsync(new ProductSearchDto { Page = 0, PageSize = 0 });

            result.Page.Should().Be(1);
            result.PageSize.Should().Be(20);
        }
    }
}
