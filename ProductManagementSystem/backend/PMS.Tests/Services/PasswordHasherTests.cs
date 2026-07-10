using FluentAssertions;
using PMS.API.Helpers;
using Xunit;

namespace PMS.Tests.Services
{
    public class PasswordHasherTests
    {
        [Fact]
        public void HashPassword_ProducesDifferentSaltsForSamePassword()
        {
            var (hash1, salt1) = PasswordHasher.HashPassword("Password123!");
            var (hash2, salt2) = PasswordHasher.HashPassword("Password123!");

            salt1.Should().NotBe(salt2);
            hash1.Should().NotBe(hash2);
        }

        [Fact]
        public void VerifyPassword_ReturnsTrue_ForCorrectPassword()
        {
            var (hash, salt) = PasswordHasher.HashPassword("MySecret1!");

            var result = PasswordHasher.VerifyPassword("MySecret1!", hash, salt);

            result.Should().BeTrue();
        }

        [Fact]
        public void VerifyPassword_ReturnsFalse_ForIncorrectPassword()
        {
            var (hash, salt) = PasswordHasher.HashPassword("MySecret1!");

            var result = PasswordHasher.VerifyPassword("WrongPassword", hash, salt);

            result.Should().BeFalse();
        }
    }
}
