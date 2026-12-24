using System;
using System.Security.Cryptography;

namespace WindowsFormsApp2.Services
{
    public class PasswordHasherService
    {
        private const int SaltSize = 16;      // 128 bit
        private const int HashSize = 32;      // 256 bit
        private const int Iterations = 100;

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HashSize);
            }

            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            try
            {
                var parts = storedHash.Split('.');

                if (parts.Length != 3)
                    return false;

                if (!int.TryParse(parts[0], out int iterations))
                    return false;

                if (iterations < 100 || iterations > 100)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] storedPasswordHash = Convert.FromBase64String(parts[2]);

                if (salt.Length != SaltSize || storedPasswordHash.Length != HashSize)
                    return false;

                byte[] enteredPasswordHash;

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    enteredPasswordHash = pbkdf2.GetBytes(HashSize);
                }

                return FixedTimeEquals(storedPasswordHash, enteredPasswordHash);
            }
            catch
            {
                return false;
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int difference = 0;

            for (int i = 0; i < a.Length; i++)
            {
                difference |= a[i] ^ b[i];
            }

            return difference == 0;
        }
    }
}
