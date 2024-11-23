using System.Security.Cryptography;

namespace CampusCourse.Security
{
    public static class HashingHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 20;
        private const int DefaultIterations = 100_000;


        public static string HashPassword(string input, int iterations = DefaultIterations)
        {
            byte[] salt = new byte[SaltSize];
            RandomNumberGenerator.Fill(salt);

            using (var pbkdf2 = new Rfc2898DeriveBytes(input, salt, iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                return $"{iterations}:{SaltSize}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
            }
        }

        public static bool VerifyPassword(string input, string storedHash)
        {
            try
            {
                var parts = storedHash.Split(':');
                if (parts.Length != 4)
                    throw new FormatException("Некорректный формат хранимого хеша.");
                
                int iterations = int.Parse(parts[0]);
                int saltSize = int.Parse(parts[1]);
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] storedHashBytes = Convert.FromBase64String(parts[3]);

                if (salt.Length != saltSize)
                    throw new FormatException("Некорректный размер соли.");

                using (var pbkdf2 = new Rfc2898DeriveBytes(input, salt, iterations, HashAlgorithmName.SHA256))
                {
                    byte[] hash = pbkdf2.GetBytes(storedHashBytes.Length);

                    return hash.SequenceEqual(storedHashBytes);
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
