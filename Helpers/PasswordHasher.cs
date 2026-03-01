using System;
using System.Security.Cryptography;
using System.Text;

namespace MedicalApp.Helpers
{
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password + "MedicalApp@Salt#2024");
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public static bool Verify(string password, string hashedPassword)
        {
            var hashOfInput = Hash(password);
            return hashOfInput.Equals(hashedPassword);
        }
    }
}
