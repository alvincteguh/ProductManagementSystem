using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PMS.API.Controllers;
using PMS.API.Models.DTOs;
using PMS.API.Services;
using PMS.API.Services.Interfaces;
using Xunit;

namespace PMS.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _productServiceMock = new();
        private readonly Mock<ILogger<ProductsController>> _loggerMock = new();
        private readonly ProductsController _sut;

        public ProductsControllerTests()
        {
            _sut = new ProductsController(_productServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithProducts()
        {
            var products = new List<ProductDto> { new() { Id = 1, Name = "A", Description = "d", Price = 10m } };
            _productServiceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(products);

            var result = await _sut.GetAll();

            var ok = result.Should().BeOfType<OkObjectResult>().Subject;
            var body = ok.Value.Should().BeOfType<ApiResponse<IEnumerable<ProductDto>>>().Subject;
            body.Data.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetById_ReturnsOk_WhenProductExists()
        {
            var product = new ProductDto { Id = 1, Name = "A", Description = "d", Price = 10m };
            _productServiceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(product);

            var result = await _sut.GetById(1);

            var ok = result.Should().BeOfType<OkObjectResult>().Subject;
            var body = ok.Value.Should().BeOfType<ApiResponse<ProductDto>>().Subject;
            body.Data!.Id.Should().Be(1);
        }

        [Fact]
        public async Task GetById_ThrowsProductNotFoundException_WhenMissing()
        {
            _productServiceMock.Setup(s => s.GetByIdAsync(404)).ReturnsAsync((ProductDto?)null);

            var act = async () => await _sut.GetById(404);

            await act.Should().ThrowAsync<ProductNotFoundException>();
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WhenValid()
        {
            var dto = new ProductCreateDto { Name = "New", Description = "d", Price = 10m };
            var created = new ProductDto { Id = 1, Name = "New", Description = "d", Price = 10m };
            _productServiceMock.Setup(s => s.CreateAsync(dto)).ReturnsAsync(created);

            var result = await _sut.Create(dto);

            var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.ActionName.Should().Be(nameof(ProductsController.GetById));
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenModelStateInvalid()
        {
            _sut.ModelState.AddModelError("Name", "Name is required");

            var result = await _sut.Create(new ProductCreateDto());

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Update_ReturnsOk_WhenProductExists()
        {
            var dto = new ProductUpdateDto { Name = "Updated", Description = "d", Price = 20m };
            var updated = new ProductDto { Id = 1, Name = "Updated", Description = "d", Price = 20m };
            _productServiceMock.Setup(s => s.UpdateAsync(1, dto)).ReturnsAsync(updated);

            var result = await _sut.Update(1, dto);

            var ok = result.Should().BeOfType<OkObjectResult>().Subject;
            var body = ok.Value.Should().BeOfType<ApiResponse<ProductDto>>().Subject;
            body.Data!.Name.Should().Be("Updated");
        }

        [Fact]
        public async Task Update_ThrowsProductNotFoundException_WhenMissing()
        {
            var dto = new ProductUpdateDto { Name = "X", Description = "d", Price = 20m };
            _productServiceMock.Setup(s => s.UpdateAsync(999, dto)).ReturnsAsync((ProductDto?)null);

            var act = async () => await _sut.Update(999, dto);

            await act.Should().ThrowAsync<ProductNotFoundException>();
        }

        [Fact]
        public async Task Delete_ReturnsOk_WhenProductExists()
        {
            _productServiceMock.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

            var result = await _sut.Delete(1);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task Delete_ThrowsProductNotFoundException_WhenMissing()
        {
            _productServiceMock.Setup(s => s.DeleteAsync(999)).ReturnsAsync(false);

            var act = async () => await _sut.Delete(999);

            await act.Should().ThrowAsync<ProductNotFoundException>();
        }

        [Fact]
        public async Task Search_ReturnsOkWithPagedResult()
        {
            var searchDto = new ProductSearchDto { Name = "phone" };
            var pagedResult = new PagedResult<ProductDto>
            {
                Items = new List<ProductDto> { new() { Id = 1, Name = "phone", Description = "d", Price = 10m } },
                TotalCount = 1,
                Page = 1,
                PageSize = 20
            };
            _productServiceMock.Setup(s => s.SearchAsync(searchDto)).ReturnsAsync(pagedResult);

            var result = await _sut.Search(searchDto);

            var ok = result.Should().BeOfType<OkObjectResult>().Subject;
            var body = ok.Value.Should().BeOfType<ApiResponse<PagedResult<ProductDto>>>().Subject;
            body.Data!.TotalCount.Should().Be(1);
        }
    }
}
