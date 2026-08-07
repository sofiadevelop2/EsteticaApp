using CapaEntidad;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timer = System.Threading.Timer;

namespace CapaDeNegocio.Services
{
    public class RecordatorioService
    {
        private readonly WhatsAppService       _whatsApp;
        private readonly IServiceScopeFactory  _scopeFactory;

        private Timer? _timer;
        private int    _corriendo = 0; // 0 = libre, 1 = ocupado (Interlocked)

        public RecordatorioService(WhatsAppService whatsApp, IServiceScopeFactory scopeFactory)
        {
            _whatsApp     = whatsApp;
            _scopeFactory = scopeFactory;
        }

        public void Iniciar()
        {
            _timer = new Timer(
                callback: async _ => await VerificarYEnviar(),
                state:    null,
                dueTime:  TimeSpan.FromMinutes(1),
                period:   TimeSpan.FromMinutes(30));
        }

        public void Detener() => _timer?.Dispose();

        private async Task VerificarYEnviar()
        {
            // Previene ejecuciones superpuestas sin bloquear
            if (Interlocked.CompareExchange(ref _corriendo, 1, 0) != 0) return;

            try
            {
                // Cada invocación obtiene su propio scope → su propio DbContext
                using var scope        = _scopeFactory.CreateScope();
                var reservaService     = scope.ServiceProvider.GetRequiredService<ReservationService>();
                var auditService       = scope.ServiceProvider.GetRequiredService<IAuditService>();

                var manana = DateTime.Today.AddDays(1);
                var turnosMañana = reservaService.ObtenerPorFecha(manana)
                    .Where(r => !r.IsBlock
                             && r.Status != ReservationStatus.Cancelado
                             && r.ClientId.HasValue
                             && r.Client != null)
                    .ToList();

                foreach (var turno in turnosMañana)
                {
                    if (turno.Client == null || string.IsNullOrEmpty(turno.Client.PhoneNumber)) continue;

                    bool yaEnviado = YaSeEnvioRecordatorio(auditService, turno.ReservationId);
                    if (yaEnviado) continue;

                    string nombreCompleto = $"{turno.Client.FirstName} {turno.Client.LastName}".Trim();
                    bool exito = await _whatsApp.EnviarRecordatorioAsync(
                        telefono:       turno.Client.PhoneNumber,
                        nombreCliente:  nombreCompleto,
                        nombreServicio: turno.Service?.Name ?? "tu turno",
                        fechaTurno:     turno.Date);

                    if (exito)
                    {
                        auditService.RegistrarLog(
                            null, "Sistema",
                            "WhatsApp",
                            "RECORDATORIO_ENVIADO",
                            $"Turno #{turno.ReservationId} — {nombreCompleto} — {turno.Date:dd/MM HH:mm}");
                    }
                }
            }
            catch { /* no interrumpir la app si falla */ }
            finally
            {
                Interlocked.Exchange(ref _corriendo, 0);
            }
        }

        private static bool YaSeEnvioRecordatorio(IAuditService auditService, int reservationId)
        {
            try
            {
                return auditService.ExisteLog(
                    "RECORDATORIO_ENVIADO",
                    $"Turno #{reservationId}",
                    DateTime.Today);
            }
            catch { return false; }
        }

        public async Task<bool> EnviarManual(Reservation turno)
        {
            if (turno.Client == null || string.IsNullOrEmpty(turno.Client.PhoneNumber)) return false;

            string nombreCompleto = $"{turno.Client.FirstName} {turno.Client.LastName}".Trim();
            return await _whatsApp.EnviarRecordatorioAsync(
                telefono:       turno.Client.PhoneNumber,
                nombreCliente:  nombreCompleto,
                nombreServicio: turno.Service?.Name ?? "tu turno",
                fechaTurno:     turno.Date);
        }
    }
}
