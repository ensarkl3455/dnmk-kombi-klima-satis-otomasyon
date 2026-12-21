using System;
using System.Security.Cryptography;
using System.Text;

namespace DnmkSatisOtomasyon.Services
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100000;

        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;

            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(password), salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(KeySize);
                return $"pbkdf2:{Iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
            }
        }

        public static bool VerifyPassword(string inputPassword, string storedPassword)
        {
            if (string.IsNullOrEmpty(inputPassword) || string.IsNullOrEmpty(storedPassword))
                return false;

            if (storedPassword.StartsWith("pbkdf2:", StringComparison.OrdinalIgnoreCase))
            {
                var parts = storedPassword.Split(':');
                if (parts.Length == 4 && int.TryParse(parts[1], out int iterations))
                {
                    try
                    {
                        byte[] salt = Convert.FromBase64String(parts[2]);
                        byte[] storedHash = Convert.FromBase64String(parts[3]);
                        using (var pbkdf2 = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(inputPassword), salt, iterations, HashAlgorithmName.SHA256))
                        {
                            byte[] computedHash = pbkdf2.GetBytes(storedHash.Length);
                            return FixedTimeEquals(computedHash, storedHash);
                        }
                    }
                    catch
                    {
                        return false;
                    }
                }
            }

            if (IsLegacySha256(storedPassword))
            {
                string legacyHash = HashLegacySha256(inputPassword);
                byte[] b1 = Encoding.UTF8.GetBytes(legacyHash.ToLowerInvariant());
                byte[] b2 = Encoding.UTF8.GetBytes(storedPassword.ToLowerInvariant());
                if (b1.Length == b2.Length) return FixedTimeEquals(b1, b2);
            }

            return string.Equals(inputPassword, storedPassword, StringComparison.Ordinal);
        }

        public static bool NeedsUpgrade(string storedPassword)
        {
            return string.IsNullOrEmpty(storedPassword) || !storedPassword.StartsWith("pbkdf2:", StringComparison.OrdinalIgnoreCase);
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        private static bool IsLegacySha256(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length != 64) return false;
            foreach (char c in password)
            {
                bool isHex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!isHex) return false;
            }
            return true;
        }

        private static string HashLegacySha256(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder(64);
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}

