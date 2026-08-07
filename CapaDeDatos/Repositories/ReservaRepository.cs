using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class ReservaRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public ReservaRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        public Reservation GetById(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Service)
                .Include(r => r.Professional)
                .FirstOrDefault(r => r.ReservationId == id);
        }

        // En ReservationRepository o Service
        public Reservation ObtenerPorId(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Service)
                .Include(r => r.Professional)
                .FirstOrDefault(r => r.ReservationId == id);
        }

        // ── Validaciones de estado activo ────────────────────────────────────

        public bool ClienteEstaActivo(int clientId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Clients.Any(c => c.ClientId == clientId && c.IsActive);
        }

        public bool ServicioEstaActivo(int serviceId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Services.Any(s => s.ServiceId == serviceId && s.IsActive);
        }

        public bool ProfesionalEstaActivo(int professionalId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Professionals.Any(p => p.ProfessionalId == professionalId && p.IsActive);
        }

        public List<Reservation> ListarPorRango(int professionalId, DateTime desde, DateTime hasta)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.Reservations
                .AsNoTracking()
                .Include(r => r.Client)
                .Include(r => r.Service)
                .Include(r => r.Professional)
                .Where(r => r.Date >= desde && r.EndDate <= hasta);

            if (professionalId > 0)
                query = query.Where(r => r.ProfessionalId == professionalId);

            return query.OrderBy(r => r.Date).ToList();
        }

        public void Add(Reservation entity)
        {
            using var ctx = _factory.CreateDbContext();
            ctx.Reservations.Add(entity);
            ctx.SaveChanges();
        }

        public void Update(Reservation reserva)
        {
            using var ctx = _factory.CreateDbContext();
            var db = ctx.Reservations.Find(reserva.ReservationId);
            if (db == null) throw new InvalidOperationException($"Reserva {reserva.ReservationId} no encontrada.");

            db.Status = reserva.Status;
            db.SaleId = reserva.SaleId;

            ctx.SaveChanges();
        }

        public void Guardar(Reservation reserva)
        {
            try
            {
                using var ctx = _factory.CreateDbContext();
                if (reserva.ReservationId == 0)
                {
                    // Desanclar nav props para evitar conflictos con entidades ya trackeadas
                    reserva.Client = null;
                    reserva.Service = null;
                    reserva.Professional = null!;
                    reserva.Sale = null;

                    ctx.Reservations.Add(reserva);
                }
                else
                {
                    var db = ctx.Reservations.Find(reserva.ReservationId);
                    if (db == null) throw new InvalidOperationException($"Reserva {reserva.ReservationId} no encontrada.");

                    // Asignación explícita campo-por-campo (los scalars editables de Reservation)
                    db.ClientId       = reserva.ClientId;
                    db.ProfessionalId = reserva.ProfessionalId;
                    db.ServiceId      = reserva.ServiceId;
                    db.Date           = reserva.Date;
                    db.EndDate        = reserva.EndDate;
                    db.AgreedPrice    = reserva.AgreedPrice;
                    db.Status         = reserva.Status;
                    db.IsBlock        = reserva.IsBlock;
                    db.BlockReason    = reserva.BlockReason;
                    db.Title          = reserva.Title;
                    db.SaleId         = reserva.SaleId;
                    db.PaymentMethod  = reserva.PaymentMethod;
                    db.Observation    = reserva.Observation;
                }

                ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                string inner = ex.InnerException?.Message ?? "";
                string details = ex.InnerException?.InnerException?.Message ?? "";
                string msg = string.IsNullOrEmpty(details) ? inner : $"{inner}\n\nDetalles: {details}";
                throw new Exception(string.IsNullOrEmpty(msg) ? ex.Message : msg, ex);
            }
        }

        public void Eliminar(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var reserva = ctx.Reservations.Find(id);
            if (reserva != null)
            {
                ctx.Reservations.Remove(reserva);
                ctx.SaveChanges();
            }
        }

        public bool ExisteCruseDeHorario(int professionalId, DateTime inicio, DateTime fin, int excluirId = 0)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations.Any(r =>
                r.ProfessionalId == professionalId &&
                r.ReservationId != excluirId &&
                // Bloqueos siempre ocupan; reservas solo si están en estado activo
                (r.IsBlock || r.Status == ReservationStatus.Pendiente || r.Status == ReservationStatus.Confirmado || r.Status == ReservationStatus.EnCurso) &&
                // Fórmula estándar de solapamiento de intervalos
                r.Date < fin && r.EndDate > inicio);
        }

        // Batch load: minimal reservation data for stats panel (avoids N+1 in client grid)
        public List<(int ClientId, DateTime Date, string? Status, decimal AgreedPrice)> ObtenerResumenParaClientes(List<int> clientIds)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations
                .AsNoTracking()
                .Where(r => r.ClientId.HasValue && clientIds.Contains(r.ClientId.Value))
                .Select(r => new { r.ClientId, r.Date, r.Status, r.AgreedPrice })
                .ToList()
                .Select(r => (r.ClientId!.Value, r.Date, r.Status, r.AgreedPrice))
                .ToList();
        }

        public List<Reservation> ObtenerPorCliente(int clientId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Service)
                .Include(r => r.Professional)
                .Where(r => r.ClientId == clientId)
                .OrderByDescending(r => r.Date)
                .ToList();
        }

        public List<Reservation> ObtenerPorServicio(int serviceId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Service)
                .Include(r => r.Professional)
                .Where(r => r.ServiceId == serviceId)
                .OrderByDescending(r => r.Date)
                .ToList();
        }
    }
}
