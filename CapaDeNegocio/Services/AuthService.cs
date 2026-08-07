using BCrypt.Net;
// Si te da error el using, asegúrate de haber instalado el paquete NuGet "BCrypt.Net-Next"

namespace CapaDeNegocio
{
    public class AuthService : IAuthService
    {
        // Encriptar
        public string HashPassword(string password)
        {
            // BCrypt genera su propio Salt internamente. No necesitas hacer nada más.
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Verificar
        public bool VerifyPassword(string inputPassword, string storedHash)
        {
            try
            {
                // Verifica si la pass ingresada coincide con el hash de la BD
                return BCrypt.Net.BCrypt.Verify(inputPassword, storedHash);
            }
            catch
            {
                return false;
            }
        }
    }
}