using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace CapaDeDatos
{
    public class RecuperacionRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public RecuperacionRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        public void GuardarToken(int userId, string token, DateTime expiracion)
        {
            using var ctx = _factory.CreateDbContext();
            var user = ctx.Users.Find(userId);
            if (user != null)
            {
                user.ResetToken = token;
                user.ResetTokenExpiry = expiracion;
                ctx.SaveChanges();
            }
        }

        public int? ValidarToken(string token)
        {
            using var ctx = _factory.CreateDbContext();
            var user = ctx.Users.FirstOrDefault(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.Now);
            return user?.UserId;
        }

        public void EliminarToken(string token)
        {
            using var ctx = _factory.CreateDbContext();
            var user = ctx.Users.FirstOrDefault(u => u.ResetToken == token);
            if (user != null)
            {
                user.ResetToken = null;
                user.ResetTokenExpiry = null;
                ctx.SaveChanges();
            }
        }

        public void EliminarExpirados()
        {
            // Lógica para limpiar tokens viejos si fuera necesario
            // En este esquema simple, simplemente se sobrescriben o se ignoran si fecha < Now
        }
    }
}