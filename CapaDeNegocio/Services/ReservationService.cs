﻿using CapaDeDatos;
using CapaDeDatos.Repositories;
using CapaDeNegocio.Services;
using CapaEntidad;
using Microsoft.EntityFrameworkCore;

namespace CapaDeNegocio
{
    public class ReservationService
    {
        private readonly ReservaRepository _repo;
        private readonly IAuditService _auditService;
        private readonly ProfessionalScheduleService _scheduleService;
        private readonly ServiceProductRepository _serviceProductRepo;
        private readonly StockMovementService _stockService;
        public event Action? OnReservasChanged;

        public ReservationService(
            ReservaRepository repo,
            IAuditService auditService,
            ProfessionalScheduleService scheduleService,
            ServiceProductRepository serviceProductRepo,
            StockMovementService stockService)
        {
            _repo = repo;
            _auditService = auditService;
            _scheduleService = scheduleService;
            _serviceProductRepo = serviceProductRepo;
            _stockService = stockService;
        }
        public List<Reservation> ObtenerPorFecha(DateTime fecha)
        {
            var fin = fecha.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            return _repo.ListarPorRango(0, fecha.Date, fin);
        }

        public void Eliminar(int id, int? currentUserId = null, string? currentUserName = null)
        {
            // 1. Buscamos la reserva antes de borrar para validar su estado
            var reserva = _repo.ObtenerPorId(id);

            if (reserva == null)
                throw new Exception("La reserva no existe.");

            // 2. Regla de Oro: Si ya pasó por caja, no se puede borrar así nomás
            if (reserva.Status == ReservationStatus.Completado)
            {
                throw new InvalidOperationException("No se puede eliminar una reserva que ya ha sido completada. Debe anular la venta primero.");
            }

            // 3. Si todo está bien, procedemos
            _repo.Eliminar(id);

            // 4. Notificar a la Agenda para que desaparezca el cuadradito
            OnReservasChanged?.Invoke();
            
            // 5. Auditoría
            string tipo = reserva.IsBlock ? "Bloqueo" : "Reserva";
            string detalle = $"{tipo} eliminado. Fecha: {reserva.Date:dd/MM/yyyy HH:mm}";
            if (!reserva.IsBlock && reserva.ClientId.HasValue)
            {
                detalle += $", Cliente ID: {reserva.ClientId}";
            }
            
            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Agenda", "ELIMINAR", detalle);
        }
        public void GuardarReserva(Reservation reserva, int? currentUserId = null, string? currentUserName = null)
        {
            if (reserva == null) throw new ArgumentNullException(nameof(reserva));

            // 1. Validar solapamiento SOLO para el mismo profesional
            // Permitir mismo horario en diferentes profesionales
            if (_repo.ExisteCruseDeHorario(reserva.ProfessionalId, reserva.Date, reserva.EndDate, reserva.ReservationId))
            {
                throw new InvalidOperationException($"El profesional ya tiene un turno asignado en este horario.\n\nSi desea asignar este horario a otro profesional, seleccione un profesional diferente.");
            }

            // 2. Si es un Bloqueo, forzamos valores de limpieza
            if (reserva.IsBlock)
            {
                reserva.ClientId = null;
                reserva.ServiceId = null;
                reserva.AgreedPrice = 0;
                // Si es bloqueo horario, forzar Status válido para no romper constraints
                if (!new[] { ReservationStatus.Pendiente, ReservationStatus.Confirmado, ReservationStatus.EnCurso, ReservationStatus.Completado, ReservationStatus.Cancelado }
                    .Contains(reserva.Status))
                {
                    reserva.Status = ReservationStatus.Pendiente;
                }
            }
            else
            {
                // Si es Reserva, validar que tenga cliente y servicio
                if (reserva.ClientId == null) throw new Exception("Debe seleccionar un cliente.");
                if (reserva.ServiceId == null) throw new Exception("Debe seleccionar un servicio.");

                // Validar que las entidades estén activas
                if (!_repo.ClienteEstaActivo(reserva.ClientId.Value))
                    throw new InvalidOperationException(
                        "El cliente seleccionado está INACTIVO y no puede recibir turnos.\n" +
                        "Active el cliente desde el módulo de Clientes para poder asignarle un turno.");

                if (!_repo.ServicioEstaActivo(reserva.ServiceId.Value))
                    throw new InvalidOperationException(
                        "El servicio seleccionado está INACTIVO y no puede usarse en nuevas reservas.\n" +
                        "Active el servicio desde el módulo de Servicios para poder usarlo.");

                if (!_repo.ProfesionalEstaActivo(reserva.ProfessionalId))
                    throw new InvalidOperationException(
                        "El profesional seleccionado está INACTIVO y no puede recibir turnos.\n" +
                        "Active el profesional desde el módulo de Profesionales para poder asignarle turnos.");

                // Validar horario laboral solo si el profesional tiene horarios configurados
                var horarios = _scheduleService.ObtenerHorariosPorProfesional(reserva.ProfessionalId);
                if (horarios.Any())
                {
                    int dw = (int)reserva.Date.DayOfWeek;
                    if (dw == 0) dw = 7;
                    string nombreDia = _scheduleService.ObtenerNombreDia(dw);
                    var horarioDia = horarios.FirstOrDefault(h => h.DayOfWeek == dw);

                    if (horarioDia == null || !horarioDia.IsWorkingDay)
                        throw new InvalidOperationException(
                            $"El profesional no trabaja los {nombreDia}.\n" +
                            "Habilitá ese día en Configuración → Profesionales → Ver horario.");

                    if (!_scheduleService.EsHorarioLaboral(
                            reserva.ProfessionalId,
                            reserva.Date.Date,
                            reserva.Date.TimeOfDay,
                            reserva.EndDate.TimeOfDay))
                        throw new InvalidOperationException(
                            $"El horario {reserva.Date:HH:mm}–{reserva.EndDate:HH:mm} está fuera del rango laboral del profesional los {nombreDia} " +
                            $"({horarioDia.StartTime:hh\\:mm}–{horarioDia.EndTime:hh\\:mm}).\n" +
                            "Revisá el horario en Configuración → Profesionales → Ver horario.");
                }
            }
            
            // COMENTADO: Permitir múltiples turnos por cliente el mismo día
            // if (!reserva.IsBlock && reserva.ClientId.HasValue)
            // {
            //     if (_repo.TieneTurnoElMismoDia(reserva.ClientId.Value, reserva.Date, reserva.ReservationId))
            //     {
            //         // Lanzamos una excepción de negocio
            //         throw new InvalidOperationException("Atención: El cliente ya posee otro turno agendado para este mismo día.");
            //     }
            // }
            
            bool esNuevo = reserva.ReservationId == 0;
            _repo.Guardar(reserva);
            OnReservasChanged?.Invoke();
            
            // 3. Auditoría
            string tipo = reserva.IsBlock ? "Bloqueo" : "Reserva";
            string accion = esNuevo ? "CREAR" : "EDITAR";
            // Concordancia de género: Reserva → creada/editada, Bloqueo → creado/editado
            string verboCreado = reserva.IsBlock ? "creado" : "creada";
            string verboEditado = reserva.IsBlock ? "editado" : "editada";
            string detalle = esNuevo
                ? $"{tipo} {verboCreado}. Fecha: {reserva.Date:dd/MM/yyyy HH:mm}"
                : $"{tipo} {verboEditado} (ID: {reserva.ReservationId}). Fecha: {reserva.Date:dd/MM/yyyy HH:mm}";
                
            if (!reserva.IsBlock && reserva.ClientId.HasValue)
            {
                detalle += $", Cliente ID: {reserva.ClientId}";
            }
            if (reserva.ServiceId.HasValue)
            {
                detalle += $", Servicio ID: {reserva.ServiceId}";
            }
            
            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Agenda", accion, detalle);
        }
        /// <summary>
        /// Marca una reserva como "Completado" (estado final que indica que el servicio se prestó
        /// y/o se cobró). Único punto de entrada para este cambio de estado — evita que el código
        /// asigne strings sueltos como "Pagada" o "Completado" desde varios lugares.
        /// </summary>
        public void CompletarReserva(int reservationId, int? currentUserId = null, string? currentUserName = null, int? saleId = null)
        {
            var reserva = _repo.ObtenerPorId(reservationId);
            if (reserva == null) throw new Exception("Reserva no encontrada");

            // Idempotente: si ya está completada, no hacemos nada (evita auditoría duplicada).
            if (string.Equals(reserva.Status, ReservationStatus.Completado, StringComparison.OrdinalIgnoreCase))
                return;

            reserva.Status = ReservationStatus.Completado;
            if (saleId.HasValue) reserva.SaleId = saleId;
            _repo.Update(reserva);
            OnReservasChanged?.Invoke();

            // Auditoría
            string detalle = $"Reserva (ID: {reservationId}) marcada como Completada. Fecha: {reserva.Date:dd/MM/yyyy HH:mm}";
            if (reserva.ClientId.HasValue)
            {
                detalle += $", Cliente ID: {reserva.ClientId}";
            }
            if (saleId.HasValue)
            {
                detalle += $", Venta ID: {saleId}";
            }

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Agenda", "COMPLETAR RESERVA", detalle);

            // Descuento automático de stock (consumo interno). Nunca bloquea el completar reserva.
            AplicarConsumoInterno(reserva, currentUserId, currentUserName);
        }

        /// <summary>
        /// Descuenta del stock los productos asociados al servicio de la reserva
        /// (tabla ServiceProducts). Genera un StockMovement por producto con
        /// Origin="CONSUMO_INTERNO". Si algún producto queda con stock negativo,
        /// registra advertencia en auditoría pero NO bloquea la finalización.
        /// </summary>
        private void AplicarConsumoInterno(Reservation reserva, int? currentUserId, string? currentUserName)
        {
            // Bloqueos no consumen productos. Reservas sin servicio tampoco (raro pero posible).
            if (reserva.IsBlock || !reserva.ServiceId.HasValue) return;

            List<ServiceProduct> asociados;
            try
            {
                asociados = _serviceProductRepo.ObtenerPorServicio(reserva.ServiceId.Value);
            }
            catch (Exception ex)
            {
                _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Stock",
                    "ERROR CONSUMO INTERNO",
                    $"Reserva #{reserva.ReservationId}: no se pudo consultar productos asociados. {ex.Message}");
                return;
            }

            if (asociados == null || asociados.Count == 0) return;

            // UserId del movimiento: si el profesional tiene usuario del sistema mapeado,
            // usamos ese (para poder filtrar consumo por profesional en reportes).
            // Sino, fallback al usuario que completó la reserva. Si tampoco → 0.
            int userIdMov = reserva.Professional?.UserId ?? currentUserId ?? 0;
            string servicioName = reserva.Service?.Name ?? $"ID {reserva.ServiceId}";

            var advertencias = new List<string>();
            int descontados = 0;

            foreach (var sp in asociados)
            {
                // Ceiling: si consume 0.5 y stock es entero, descuenta 1 (conservador con stock).
                int cantidad = (int)Math.Ceiling(sp.Quantity);
                if (cantidad <= 0) continue;

                try
                {
                    var (stockOk, productName, _) = _stockService.DescontarConsumoInterno(
                        productoId: sp.ProductId,
                        cantidad: cantidad,
                        reservationId: reserva.ReservationId,
                        servicioName: servicioName,
                        professionalId: reserva.ProfessionalId,
                        userId: userIdMov);

                    descontados++;
                    if (!stockOk)
                        advertencias.Add($"{productName} (stock quedó negativo)");
                }
                catch (Exception ex)
                {
                    advertencias.Add($"ProductoId {sp.ProductId} (error: {ex.Message})");
                }
            }

            // Registro final: 1 audit log con resumen. Si hubo advertencias, las incluye.
            string resumen = $"Reserva #{reserva.ReservationId} - Servicio: {servicioName} - Productos descontados: {descontados}";
            if (advertencias.Count > 0)
                resumen += $" | Advertencias: {string.Join("; ", advertencias)}";

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Stock",
                advertencias.Count > 0 ? "CONSUMO INTERNO - CON ADVERTENCIAS" : "CONSUMO INTERNO",
                resumen);
        }

        public List<Reservation> ObtenerHistorialCliente(int clientId)
            => _repo.ObtenerPorCliente(clientId);

        public List<(int ClientId, DateTime Date, string? Status, decimal AgreedPrice)> ObtenerResumenParaClientes(List<int> clientIds)
            => _repo.ObtenerResumenParaClientes(clientIds);
    }
}