using CapaEntidad.Entities;

namespace CapaDeNegocio
{
    public interface IAuditService
    {
        void RegistrarLog(int? userId, string userName, string modulo, string accion, string detalles);
        List<AuditLog> ObtenerLogs(DateTime desde, DateTime hasta, int? userId = null, string busqueda = "");
        bool ExisteLog(string accion, string detalleContiene, DateTime fecha);
    }
}
