using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using PMS.API.Models;
using PMS.API.Repositories;
using PMS.Tests.Helpers;
using Xunit;

namespace PMS.Tests.Repositories
{
    public class ProductRepositoryTests
    {
        private static async Task<ProductRepository> SeedRepositoryAsync()
        {
            var context = TestDbContextFactory.Create();
            var repo = new ProductRepository(context);

            var products = new[]
            {
                new Product { Name = "iPhone 15", Description = "Apple smartphone", Price = 999m, CreatedAt = DateTime.UtcNow.AddDays(-3) },
                new Product { Name = "iPhone 15 Pro", Description = "Apple smartphone pro", Price = 1199m, CreatedAt = DateTime.UtcNow.AddDays(-2) },
                new Product { Name = "Galaxy S24", Description = "Samsung smartphone", Price = 899m, CreatedAt = DateTime.UtcNow.AddDays(-1) },
                new Product { Name = "Pixel 9", Description = "Google smartphone", Price = 799m, CreatedAt = DateTime.UtcNow }
            };

            foreach (var p in products) await repo.AddAsync(p);
            await repo.SaveChangesAsync();

            return repo;
        }

        [Fact]
        public async Task AddAsync_PersistsProduct()
        {
            var context = TestDbContextFactory.Create();
            var repo = new ProductRepository(context);
            var product = new Product { Name = "Test", Description = "Desc", Price = 10m };

            await repo.AddAsync(product);
            await repo.SaveChangesAsync();

            var stored = await repo.GetByIdAsync(product.Id);
            stored.Should().NotBeNull();
            stored!.Name.Should().Be("Test");
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
        {
            var context = TestDbContextFactory.Create();
            var repo = new ProductRepository(context);

            var result = await repo.GetByIdAsync(999);

            result.Should().BeNull();
        }

        [Fact]
        public async Task SearchAsync_FiltersByName()
        {
            var repo = await SeedRepositoryAsync();

            var (items, total) = await repo.SearchAsync("iPhone", null, null, 1, 20);

            total.Should().Be(2);
            items.Should().OnlyContain(p => p.Name.Contains("iPhone"));
        }

        [Fact]
        public async Task SearchAsync_FiltersByPriceRange()
        {
            var repo = await SeedRepositoryAsync();

            var (items, total) = await repo.SearchAsync(null, 800m, 1000m, 1, 20);

            total.Should().Be(2);
            items.Should().OnlyContain(p => p.Price >= 800m && p.Price <= 1000m);
        }

        [Fact]
        public async Task SearchAsync_CombinesNameAndPriceFilters()
        {
            var repo = await SeedRepositoryAsync();

            var (items, total) = await repo.SearchAsync("iPhone", null, 1000m, 1, 20);

            total.Should().Be(1);
            items.First().Name.Should().Be("iPhone 15");
        }

        [Fact]
        public async Task SearchAsync_RespectsPaging()
        {
            var repo = await SeedRepositoryAsync();

            var (items, total) = await repo.SearchAsync(null, null, null, 1, 2);

            total.Should().Be(4);
            items.Should().HaveCount(2);
        }

        [Fact]
        public async Task Update_ModifiesExistingProduct()
        {
            var context = TestDbContextFactory.Create();
            var repo = new ProductRepository(context);
            var product = new Product { Name = "Old", Description = "Old desc", Price = 5m };
            await repo.AddAsync(product);
            await repo.SaveChangesAsync();

            product.Name = "New";
            repo.Update(product);
            await repo.SaveChangesAsync();

            var updated = await repo.GetByIdAsync(product.Id);
            updated!.Name.Should().Be("New");
        }

        [Fact]
        public async Task Remove_DeletesProduct()
        {
            var context = TestDbContextFactory.Create();
            var repo = new ProductRepository(context);
            var product = new Product { Name = "ToDelete", Description = "Desc", Price = 5m };
            await repo.AddAsync(product);
            await repo.SaveChangesAsync();

            repo.Remove(product);
            await repo.SaveChangesAsync();

            var result = await repo.GetByIdAsync(product.Id);
            result.Should().BeNull();
        }
    }
}
