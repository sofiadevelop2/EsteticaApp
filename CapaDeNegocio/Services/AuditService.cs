using CapaDeDatos;
using CapaEntidad.Entities;

namespace CapaDeNegocio
{
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _auditRepository;

        public AuditService(IAuditRepository auditRepository)
        {
            _auditRepository = auditRepository;
        }

        public void RegistrarLog(int? userId, string userName, string modulo, string accion, string detalles)
        {
            try
            {
                var log = new AuditLog
                {
                    Fecha = DateTime.Now,
                    UserId = userId == 0 ? null : userId,
                    UserNameSnapshot = userName,
                    Modulo = modulo,
                    Accion = accion,
                    Detalles = detalles
                };

                _auditRepository.Registrar(log);
            }
            catch (Exception ex)
            {
                // Log diagnóstico — la auditoría no debe interrumpir la operación principal
                System.Diagnostics.Debug.WriteLine($"ERROR AUDITORÍA: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            }
        }

        public List<AuditLog> ObtenerLogs(DateTime desde, DateTime hasta, int? userId = null, string busqueda = "")
        {
            return _auditRepository.ObtenerLogs(desde, hasta, userId, busqueda);
        }

        public bool ExisteLog(string accion, string detalleContiene, DateTime fecha)
        {
            return _auditRepository.ExisteLog(accion, detalleContiene, fecha);
        }
    }
}
