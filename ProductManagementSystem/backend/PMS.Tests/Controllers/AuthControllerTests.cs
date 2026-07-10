using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PMS.API.Controllers;
using PMS.API.Models.DTOs;
using PMS.API.Services.Interfaces;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace PMS.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock = new();
        private readonly Mock<ILogger<AuthController>> _loggerMock = new();
        private readonly AuthController _sut;

        public AuthControllerTests()
        {
            _sut = new AuthController(_authServiceMock.Object, _loggerMock.Object);
        }

        private static void SetAuthenticatedUser(AuthController controller, int userId)
        {
            var claims = new List<Claim> { new Claim("uid", userId.ToString()) };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };
        }

        [Fact]
        public async Task Register_ReturnsOk_WhenSuccessful()
        {
            var dto = new RegisterDto { UserId = "user1", Password = "Password1!" };
            var response = new AuthResponseDto { Token = "tok", UserId = "user1", ExpiresAt = DateTime.UtcNow.AddHours(1) };
            _authServiceMock.Setup(s => s.RegisterAsync(dto)).ReturnsAsync(response);

            var result = await _sut.Register(dto);

            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var body = okResult.Value.Should().BeOfType<ApiResponse<AuthResponseDto>>().Subject;
            body.Success.Should().BeTrue();
            body.Data!.Token.Should().Be("tok");
        }

        [Fact]
        public async Task Register_ReturnsBadRequest_WhenModelStateInvalid()
        {
            _sut.ModelState.AddModelError("UserId", "User ID is required");

            var result = await _sut.Register(new RegisterDto());

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Login_ReturnsOk_WhenSuccessful()
        {
            var dto = new LoginDto { UserId = "user1", Password = "Password1!" };
            var response = new AuthResponseDto { Token = "tok", UserId = "user1", ExpiresAt = DateTime.UtcNow.AddHours(1) };
            _authServiceMock.Setup(s => s.LoginAsync(dto)).ReturnsAsync(response);

            var result = await _sut.Login(dto);

            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var body = okResult.Value.Should().BeOfType<ApiResponse<AuthResponseDto>>().Subject;
            body.Data!.UserId.Should().Be("user1");
        }

        [Fact]
        public async Task Login_ReturnsBadRequest_WhenModelStateInvalid()
        {
            _sut.ModelState.AddModelError("Password", "Password is required");

            var result = await _sut.Login(new LoginDto());

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task ChangePassword_ReturnsOk_WhenSuccessful()
        {
            SetAuthenticatedUser(_sut, 5);
            var dto = new ChangePasswordDto { NewPassword = "New1!" };
            _authServiceMock.Setup(s => s.ChangePasswordAsync(dto)).Returns(Task.CompletedTask);

            var result = await _sut.ChangePassword(dto);

            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var body = okResult.Value.Should().BeOfType<ApiResponse<object>>().Subject;
            body.Success.Should().BeTrue();
            _authServiceMock.Verify(s => s.ChangePasswordAsync(dto), Times.Once);
        }

        [Fact]
        public async Task ChangePassword_ReturnsBadRequest_WhenModelStateInvalid()
        {
            SetAuthenticatedUser(_sut, 5);
            _sut.ModelState.AddModelError("NewPassword", "New password is required");

            var result = await _sut.ChangePassword(new ChangePasswordDto());

            result.Should().BeOfType<BadRequestObjectResult>();
            _authServiceMock.Verify(s => s.ChangePasswordAsync(It.IsAny<ChangePasswordDto>()), Times.Never);
        }

    }
}
