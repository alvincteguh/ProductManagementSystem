using System.Threading.Tasks;
using FluentAssertions;
using PMS.API.Models;
using PMS.API.Repositories;
using PMS.Tests.Helpers;
using Xunit;

namespace PMS.Tests.Repositories
{
    public class UserRepositoryTests
    {
        [Fact]
        public async Task GetByUserIdAsync_ReturnsUser_WhenExists()
        {
            var context = TestDbContextFactory.Create();
            var repo = new UserRepository(context);
            var user = new User { UserId = "john", PasswordHash = "h", PasswordSalt = "s" };
            await repo.AddAsync(user);
            await repo.SaveChangesAsync();

            var result = await repo.GetByUserIdAsync("john");

            result.Should().NotBeNull();
            result!.UserId.Should().Be("john");
        }

        [Fact]
        public async Task GetByUserIdAsync_ReturnsNull_WhenNotFound()
        {
            var context = TestDbContextFactory.Create();
            var repo = new UserRepository(context);

            var result = await repo.GetByUserIdAsync("nobody");

            result.Should().BeNull();
        }

        [Fact]
        public async Task UserExistsAsync_ReturnsTrue_WhenUserRegistered()
        {
            var context = TestDbContextFactory.Create();
            var repo = new UserRepository(context);
            await repo.AddAsync(new User { UserId = "jane", PasswordHash = "h", PasswordSalt = "s" });
            await repo.SaveChangesAsync();

            var exists = await repo.UserExistsAsync("jane");

            exists.Should().BeTrue();
        }

        [Fact]
        public async Task UserExistsAsync_ReturnsFalse_WhenUserNotRegistered()
        {
            var context = TestDbContextFactory.Create();
            var repo = new UserRepository(context);

            var exists = await repo.UserExistsAsync("ghost");

            exists.Should().BeFalse();
        }
    }
}
