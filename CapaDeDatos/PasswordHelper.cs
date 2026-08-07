using BCrypt.Net;

namespace CapaDeDatos
{
        public static class PasswordHelper
        {
            public static string HashPassword(string password)
            {
                return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
            }

            public static bool VerifyPassword(string inputPassword, string storedHash)
            {
                return BCrypt.Net.BCrypt.Verify(inputPassword, storedHash);
            }
        }
    }
