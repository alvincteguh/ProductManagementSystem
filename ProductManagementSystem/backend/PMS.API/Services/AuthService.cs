using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using PMS.API.Helpers;
using PMS.API.Models;
using PMS.API.Models.DTOs;
using PMS.API.Repositories.Interfaces;
using PMS.API.Services.Interfaces;

namespace PMS.API.Services
{
    public class DuplicateUserException : Exception
    {
        public DuplicateUserException(string message) : base(message) { }
    }

    public class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException(string message) : base(message) { }
    }

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUserRepository userRepository, ITokenService tokenService, ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await _userRepository.UserExistsAsync(dto.UserId))
            {
                _logger.LogWarning("Registration attempt with existing User ID {UserId}", dto.UserId);
                throw new DuplicateUserException($"User ID '{dto.UserId}' is already registered.");
            }

            var (hash, salt) = PasswordHasher.HashPassword(dto.Password);

            var user = new User
            {
                UserId = dto.UserId,
                PasswordHash = hash,
                PasswordSalt = salt,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            _logger.LogInformation("New user registered: {UserId}", dto.UserId);

            var token = _tokenService.GenerateToken(user);
            return new AuthResponseDto { Token = token, UserId = user.UserId, ExpiresAt = _tokenService.GetExpiryUtc() };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByUserIdAsync(dto.UserId);

            if (user is null || !PasswordHasher.VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
            {
                _logger.LogWarning("Failed login attempt for User ID {UserId}", dto.UserId);
                throw new InvalidCredentialsException("Invalid User ID or password.");
            }

            _logger.LogInformation("User logged in: {UserId}", dto.UserId);

            var token = _tokenService.GenerateToken(user);
            return new AuthResponseDto { Token = token, UserId = user.UserId, ExpiresAt = _tokenService.GetExpiryUtc() };
        }

        public async Task ChangePasswordAsync(ChangePasswordDto dto)
        {
            var user = await _userRepository.GetByUserIdAsync(dto.UserId);

            if (user == null)
            {
                _logger.LogWarning("Change password failed for User ID {UserId}: user not found", dto.UserId);
                throw new InvalidCredentialsException("User ID is incorrect.");
            }

            var (hash, salt) = PasswordHasher.HashPassword(dto.NewPassword);
            user.PasswordHash = hash;
            user.PasswordSalt = salt;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            _logger.LogInformation("Password changed for User ID {UserId}", user.UserId);
        }
    }
}
