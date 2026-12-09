using System;
using System.Security.Cryptography;
using System.Text;

namespace MyFirstConsoleApplication.DataTransformationTechniques
{
    public static class Hashing
    {
        public static (string HashBase64, string SaltBase64) HashPassword(string userPassword)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password: Encoding.UTF8.GetBytes(userPassword),
                salt: salt,
                iterations: 210_000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: 32);

            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        public static bool VerifyPassword(string userPassword, string storedHashBase64, string storedSaltBase64)
        {
            byte[] salt = Convert.FromBase64String(storedSaltBase64);
            byte[] expectedHash = Convert.FromBase64String(storedHashBase64);

            byte[] computedHash = Rfc2898DeriveBytes.Pbkdf2(
                password: Encoding.UTF8.GetBytes(userPassword),
                salt: salt,
                iterations: 210_000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: 32);

            return CryptographicOperations.FixedTimeEquals(computedHash, expectedHash);
        }
    }
}