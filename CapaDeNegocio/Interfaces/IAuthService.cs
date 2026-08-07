namespace CapaDeNegocio
{
    public interface IAuthService
    {
        string HashPassword(string password);
        bool VerifyPassword(string inputPassword, string storedHash);
    }
}
