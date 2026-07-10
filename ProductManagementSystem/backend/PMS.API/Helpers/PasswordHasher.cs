using System;
using System.Security.Cryptography;

namespace PMS.API.Helpers
{
    /// <summary>
    /// PBKDF2-based password hashing (no external dependency required).
    /// Each password gets a unique random salt; hash + salt are stored separately.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100_000;
        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

        public static (string Hash, string Salt) HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        public static bool VerifyPassword(string password, string storedHash, string storedSalt)
        {
            var salt = Convert.FromBase64String(storedSalt);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);
            var computedHash = Convert.ToBase64String(hash);
            return CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(computedHash), Convert.FromBase64String(storedHash));
        }
    }
}
