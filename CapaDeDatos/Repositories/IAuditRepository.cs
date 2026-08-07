using CapaEntidad.Entities;

namespace CapaDeDatos
{
    public interface IAuditRepository
    {
        void Registrar(AuditLog log);
        List<AuditLog> ObtenerLogs(DateTime desde, DateTime hasta, int? userId = null, string busqueda = "");
        bool ExisteLog(string accion, string detalleContiene, DateTime fecha);
    }
}
