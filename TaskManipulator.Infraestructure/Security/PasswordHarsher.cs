using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace TaskManipulator.Infraestructure.Security
{
    public class PasswordHarsher
    {
        private const int SaltSize = 16;       // 128 bits
        private const int HashSize = 32;       // 256 bits
        private const int Iterations = 600_000;

        public static (string Salt, string Hash) HashPassword(
            string password,
            string pepper)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password + pepper);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                passwordBytes,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return (
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        public static bool VerifyPassword(
            string password,
            string pepper,
            string saltBase64,
            string expectedHashBase64)
        {
            byte[] salt = Convert.FromBase64String(saltBase64);
            byte[] expectedHash = Convert.FromBase64String(expectedHashBase64);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password + pepper);

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                passwordBytes,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
    }
}
