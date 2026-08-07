using CapaEntidad.Entities;
using Microsoft.EntityFrameworkCore;

namespace CapaDeDatos
{
    public class AuditRepository : IAuditRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public AuditRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        public void Registrar(AuditLog log)
        {
            using var ctx = _factory.CreateDbContext();
            try
            {
                ctx.AuditLogs.Add(log);
                ctx.SaveChanges();
            }
            catch
            {
                ctx.Entry(log).State = EntityState.Detached;
            }
        }

        public List<AuditLog> ObtenerLogs(DateTime desde, DateTime hasta, int? userId = null, string busqueda = "")
        {
            if (desde == DateTime.MinValue) desde = DateTime.Now.AddYears(-1);
            if (hasta == DateTime.MinValue) hasta = DateTime.Now.AddDays(1);

            using var ctx = _factory.CreateDbContext();
            var query = ctx.AuditLogs
                .Include(a => a.User)
                .AsNoTracking()
                .Where(a => a.Fecha >= desde && a.Fecha <= hasta);

            if (userId.HasValue && userId.Value > 0)
                query = query.Where(a => a.UserId == userId);

            if (!string.IsNullOrEmpty(busqueda))
            {
                string termino = busqueda.ToLower();
                query = query.Where(a =>
                    (a.Detalles != null && a.Detalles.ToLower().Contains(termino)) ||
                    (a.Accion != null && a.Accion.ToLower().Contains(termino)) ||
                    (a.Modulo != null && a.Modulo.ToLower().Contains(termino)) ||
                    (a.UserNameSnapshot != null && a.UserNameSnapshot.ToLower().Contains(termino))
                );
            }

            return query.OrderByDescending(a => a.Fecha).ToList();
        }

        public bool ExisteLog(string accion, string detalleContiene, DateTime fecha)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.AuditLogs.Any(l =>
                l.Accion == accion &&
                l.Detalles != null &&
                l.Detalles.Contains(detalleContiene) &&
                l.Fecha.Date == fecha.Date);
        }
    }
}
