using System;
using FluentAssertions;
using Microsoft.Extensions.Options;
using PMS.API.Models;
using PMS.API.Services;
using Xunit;

namespace PMS.Tests.Services
{
    public class TokenServiceTests
    {
        private static TokenService CreateService()
        {
            var settings = Options.Create(new JwtSettings
            {
                Secret = "unit-test-super-secret-key-must-be-32-bytes+",
                Issuer = "PMS.Test",
                Audience = "PMS.Test.Client",
                ExpiryMinutes = 30
            });
            return new TokenService(settings);
        }

        [Fact]
        public void GenerateToken_ReturnsNonEmptyJwt()
        {
            var service = CreateService();
            var user = new User { Id = 1, UserId = "testuser" };

            var token = service.GenerateToken(user);

            token.Should().NotBeNullOrWhiteSpace();
            token.Split('.').Should().HaveCount(3); // header.payload.signature
        }

        [Fact]
        public void GetExpiryUtc_ReturnsFutureDate()
        {
            var service = CreateService();

            var expiry = service.GetExpiryUtc();

            expiry.Should().BeAfter(DateTime.UtcNow);
        }
    }
}
