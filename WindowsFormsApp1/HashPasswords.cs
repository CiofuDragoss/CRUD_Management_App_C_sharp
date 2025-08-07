using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using BCrypt.Net;
using System.Security.Cryptography;
using System.Text;

namespace WindowsFormsApp1
{
    internal class HashPasswords
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iter = 5000;

        public static bool Equals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;

            int result = 0;
            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }
            return result == 0;
        }
    public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            using (var alg = new Rfc2898DeriveBytes(password,salt, Iter, HashAlgorithmName.SHA256))
            {
                byte[] hash = alg.GetBytes(HashSize);
                byte[] hashBytes = new byte[SaltSize + HashSize];
                Array.Copy(salt, 0, hashBytes, 0, SaltSize);
                Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);
                return Convert.ToBase64String(hashBytes);
            }
        }
    public static bool VerifyPassword(string password,string storedHash)
        {
            byte[] hashBytes = Convert.FromBase64String(storedHash);
            byte[] salt=new byte[SaltSize];
            Array.Copy(hashBytes, 0, salt, 0, SaltSize);
            byte[] storedHashValue= new byte[HashSize];
            Array.Copy(hashBytes, SaltSize, storedHashValue, 0, HashSize);
            using (var alg = new Rfc2898DeriveBytes(password, salt, Iter, HashAlgorithmName.SHA256))
            {
                byte[] computedHash = alg.GetBytes(HashSize);
                return Equals(storedHashValue, computedHash);
            }
        }

    }
}