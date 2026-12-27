using System;
using System.Security.Cryptography;

namespace ChurchManagementSystem.Core
{
    /// <summary>
    /// Protects passwords with salted PBKDF2-SHA512. The result cannot be turned back into the password.
    /// The database update script also compiles this file, so keep it free of newer C# syntax.
    /// </summary>
    public static class PasswordHasher
    {
        private const string Scheme = "PBKDF2-SHA512";
        private const string ExistingScheme = "PBKDF2-SHA512-ANYCASE";
        private const int Iterations = 210000;
        private const int SaltBytes = 16;
        private const int HashBytes = 32;

        public static string Hash(string password)
        {
            return Create(Scheme, password);
        }

        /// <summary>
        /// For passwords from before protected storage. The old sign-in ignored capitals and trailing spaces,
        /// so these keep working however the person is used to typing them, until they choose a new password.
        /// </summary>
        public static string HashExisting(string password)
        {
            return Create(ExistingScheme, IgnoreCase(password));
        }

        private static string IgnoreCase(string password)
        {
            return password.TrimEnd(' ').ToUpperInvariant();
        }

        private static string Create(string scheme, string password)
        {
            byte[] salt = new byte[SaltBytes];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            return string.Join("$", scheme, Iterations.ToString(), Convert.ToBase64String(salt),
                Convert.ToBase64String(Derive(password, salt, Iterations)));
        }

        public static bool Verify(string password, string stored)
        {
            string[] parts = (stored ?? "").Split('$');
            int iterations;
            if (parts.Length != 4 || (parts[0] != Scheme && parts[0] != ExistingScheme) || !int.TryParse(parts[1], out iterations)) return false;

            byte[] expected = Convert.FromBase64String(parts[3]);
            byte[] actual = Derive(parts[0] == ExistingScheme ? IgnoreCase(password ?? "") : password ?? "", Convert.FromBase64String(parts[2]), iterations);
            int difference = expected.Length ^ actual.Length;
            for (int i = 0; i < expected.Length && i < actual.Length; i++) difference |= expected[i] ^ actual[i];
            return difference == 0;
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA512))
            {
                return derive.GetBytes(HashBytes);
            }
        }
    }
}
