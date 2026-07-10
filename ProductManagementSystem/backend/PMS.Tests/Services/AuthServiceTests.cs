using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using PMS.API.Models;
using PMS.API.Models.DTOs;
using PMS.API.Repositories.Interfaces;
using PMS.API.Services;
using PMS.API.Services.Interfaces;
using Xunit;

namespace PMS.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepoMock = new();
        private readonly Mock<ITokenService> _tokenServiceMock = new();
        private readonly Mock<ILogger<AuthService>> _loggerMock = new();
        private readonly AuthService _sut;

        public AuthServiceTests()
        {
            _sut = new AuthService(_userRepoMock.Object, _tokenServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task RegisterAsync_CreatesUser_WhenUserIdIsAvailable()
        {
            _userRepoMock.Setup(r => r.UserExistsAsync("newuser")).ReturnsAsync(false);
            _tokenServiceMock.Setup(t => t.GenerateToken(It.IsAny<User>())).Returns("fake-jwt-token");
            _tokenServiceMock.Setup(t => t.GetExpiryUtc()).Returns(DateTime.UtcNow.AddHours(1));

            var result = await _sut.RegisterAsync(new RegisterDto { UserId = "newuser", Password = "Password1!" });

            result.Token.Should().Be("fake-jwt-token");
            result.UserId.Should().Be("newuser");
            _userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
            _userRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_ThrowsDuplicateUserException_WhenUserIdTaken()
        {
            _userRepoMock.Setup(r => r.UserExistsAsync("existing")).ReturnsAsync(true);

            var act = async () => await _sut.RegisterAsync(new RegisterDto { UserId = "existing", Password = "Password1!" });

            await act.Should().ThrowAsync<DuplicateUserException>();
            _userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_ReturnsToken_ForValidCredentials()
        {
            var (hash, salt) = PMS.API.Helpers.PasswordHasher.HashPassword("CorrectPassword1!");
            var user = new User { Id = 1, UserId = "john", PasswordHash = hash, PasswordSalt = salt };

            _userRepoMock.Setup(r => r.GetByUserIdAsync("john")).ReturnsAsync(user);
            _tokenServiceMock.Setup(t => t.GenerateToken(user)).Returns("valid-jwt");
            _tokenServiceMock.Setup(t => t.GetExpiryUtc()).Returns(DateTime.UtcNow.AddHours(1));

            var result = await _sut.LoginAsync(new LoginDto { UserId = "john", Password = "CorrectPassword1!" });

            result.Token.Should().Be("valid-jwt");
        }

        [Fact]
        public async Task LoginAsync_ThrowsInvalidCredentialsException_WhenUserNotFound()
        {
            _userRepoMock.Setup(r => r.GetByUserIdAsync("ghost")).ReturnsAsync((User?)null);

            var act = async () => await _sut.LoginAsync(new LoginDto { UserId = "ghost", Password = "whatever" });

            await act.Should().ThrowAsync<InvalidCredentialsException>();
        }

        [Fact]
        public async Task LoginAsync_ThrowsInvalidCredentialsException_WhenPasswordIncorrect()
        {
            var (hash, salt) = PMS.API.Helpers.PasswordHasher.HashPassword("RealPassword1!");
            var user = new User { Id = 2, UserId = "jane", PasswordHash = hash, PasswordSalt = salt };
            _userRepoMock.Setup(r => r.GetByUserIdAsync("jane")).ReturnsAsync(user);

            var act = async () => await _sut.LoginAsync(new LoginDto { UserId = "jane", Password = "WrongPassword" });

            await act.Should().ThrowAsync<InvalidCredentialsException>();
        }

        [Fact]
        public async Task ChangePasswordAsync_ThrowsInvalidCredentialsException_WhenUserNotFound()
        {
            _userRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((User?)null);

            var act = async () => await _sut.ChangePasswordAsync(999, new ChangePasswordDto { OldPassword = "x", NewPassword = "NewPassword1!" });

            await act.Should().ThrowAsync<InvalidCredentialsException>();
        }

    }
}
