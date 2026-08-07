using CapaEntidad;
using CapaEntidad.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        private string FormatearNombre(string texto) =>
            System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(texto?.Trim().ToLower() ?? "");

        public ClienteRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        public Client ObtenerPorId(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Clients
                .AsNoTracking()
                .FirstOrDefault(c => c.ClientId == id);
        }

        public List<Client> Listar(string busqueda = "", bool mostrarInactivos = false)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.Clients.AsNoTracking().AsQueryable();

            if (!mostrarInactivos)
                query = query.Where(c => c.IsActive);
            else
                query = query.Where(c => !c.IsActive); // Mostrar solo inactivos cuando se marca el checkbox

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                busqueda = busqueda.Trim().ToLower();
                query = query.Where(c =>
                    c.FirstName.ToLower().Contains(busqueda) ||
                    c.LastName.ToLower().Contains(busqueda) ||
                    (c.Email != null && c.Email.ToLower().Contains(busqueda)) ||
                    (c.PhoneNumber != null && c.PhoneNumber.Contains(busqueda)));
            }

            return query.OrderBy(c => c.LastName).ToList();
        }

        public void Guardar(Client cliente)
        {
            try
            {
                using var ctx = _factory.CreateDbContext();

                if (cliente.ClientId == 0)
                    ctx.Clients.Add(cliente);
                else
                    ctx.Entry(cliente).State = EntityState.Modified;

                ctx.SaveChanges();
            }
            catch (Exception ex)
            {
                // Si hay error de tracking, intentar con un enfoque diferente
                if (ex.Message.Contains("tracking"))
                {
                    throw new Exception("Error de seguimiento de entidades al actualizar el cliente. Esto puede ocurrir si el mismo cliente se está modificando en múltiples lugares. Intente cerrar y volver a abrir el formulario.");
                }
                else
                {
                    // Obtener detalles del error interno para mejor diagnóstico
                    string mensajeError = ex.Message;
                    if (ex.InnerException != null)
                    {
                        mensajeError += $"\n\nError interno: {ex.InnerException.Message}";
                        if (ex.InnerException.InnerException != null)
                        {
                            mensajeError += $"\n\nDetalles: {ex.InnerException.InnerException.Message}";
                        }
                    }
                    throw new Exception($"Error al guardar cliente: {mensajeError}");
                }
            }
        }

        public void EliminarFisico(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var cliente = ctx.Clients.Find(id);
            if (cliente != null)
            {
                ctx.Clients.Remove(cliente);
                ctx.SaveChanges();
            }
        }

        public decimal ObtenerDeudaCliente(int clientId)
            => ObtenerDeudaDetallada(clientId).Total;

        public DeudaDetalleDTO ObtenerDeudaDetallada(int clientId)
        {
            using var ctx = _factory.CreateDbContext();
            var ventasPendientes = ctx.Sales
                .AsNoTracking()
                .Where(s => s.ClientId == clientId
                    && s.Status.ToUpper() != SaleStatus.Pagado
                    && s.Status.ToUpper() != SaleStatus.Anulada)
                .Select(s => new { s.TotalAmount, s.AmountPaid })
                .ToList();

            var reservasPendientes = ctx.Reservations
                .AsNoTracking()
                .Where(r => r.ClientId == clientId
                    && r.Date.Date < System.DateTime.Today
                    && !r.IsBlock
                    && r.Status != ReservationStatus.Completado
                    && r.Status != ReservationStatus.Cancelado)
                .Select(r => r.AgreedPrice)
                .ToList();

            return new DeudaDetalleDTO
            {
                PendienteAbonos = ventasPendientes.Any()
                    ? ventasPendientes.Sum(s => System.Math.Max(0m, s.TotalAmount - (s.AmountPaid ?? 0m)))
                    : 0m,
                ReservasSinPago = reservasPendientes.Sum()
            };
        }

        public Dictionary<int, DeudaDetalleDTO> ObtenerDeudaDetalladaBatch(List<int> clientIds)
        {
            if (clientIds == null || clientIds.Count == 0)
                return new Dictionary<int, DeudaDetalleDTO>();

            var hoy = System.DateTime.Today;

            using var ctx = _factory.CreateDbContext();
            var ventasPendientes = ctx.Sales
                .AsNoTracking()
                .Where(s => s.ClientId.HasValue
                    && clientIds.Contains(s.ClientId.Value)
                    && s.Status.ToUpper() != SaleStatus.Pagado
                    && s.Status.ToUpper() != SaleStatus.Anulada)
                .Select(s => new { s.ClientId, s.TotalAmount, s.AmountPaid })
                .ToList();

            var reservasPendientes = ctx.Reservations
                .AsNoTracking()
                .Where(r => r.ClientId.HasValue
                    && clientIds.Contains(r.ClientId.Value)
                    && r.Date.Date < hoy
                    && !r.IsBlock
                    && r.Status != ReservationStatus.Completado
                    && r.Status != ReservationStatus.Cancelado)
                .Select(r => new { r.ClientId, r.AgreedPrice })
                .ToList();

            var pendienteAbonosByClient = ventasPendientes
                .GroupBy(v => v.ClientId!.Value)
                .ToDictionary(g => g.Key, g => g.Sum(s => System.Math.Max(0m, s.TotalAmount - (s.AmountPaid ?? 0m))));

            var reservasByClient = reservasPendientes
                .GroupBy(r => r.ClientId!.Value)
                .ToDictionary(g => g.Key, g => g.Sum(r => r.AgreedPrice));

            return clientIds.ToDictionary(
                id => id,
                id => new DeudaDetalleDTO
                {
                    PendienteAbonos = pendienteAbonosByClient.TryGetValue(id, out var pa) ? pa : 0m,
                    ReservasSinPago = reservasByClient.TryGetValue(id, out var rs) ? rs : 0m
                });
        }

        public bool TieneActividad(int clientId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations.Any(r => r.ClientId == clientId)
                || ctx.Sales.Any(s => s.ClientId == clientId);
        }

        public bool TieneReservasActivas(int clientId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations.Any(r =>
                r.ClientId == clientId &&
                !r.IsBlock &&
                r.Date >= DateTime.Today &&
                r.Status != ReservationStatus.Cancelado &&
                r.Status != ReservationStatus.Completado);
        }

        public Client? BuscarPorNombreCompleto(string firstName, string lastName, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Clients
                .AsNoTracking()
                .FirstOrDefault(c =>
                    c.FirstName.ToLower() == firstName.ToLower() &&
                    c.LastName.ToLower() == lastName.ToLower() &&
                    c.ClientId != excludeId);
        }

        public Client? BuscarPorEmail(string email, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Clients
                .AsNoTracking()
                .FirstOrDefault(c =>
                    c.Email != null &&
                    c.Email.ToLower() == email.ToLower() &&
                    c.ClientId != excludeId);
        }

        public Client? BuscarPorDNI(string dni, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Clients
                .AsNoTracking()
                .FirstOrDefault(c => c.DNI == dni && c.ClientId != excludeId);
        }

        public List<Client> BuscarParaAutocomplete(string termino)
        {
            var t = termino.Trim();
            if (string.IsNullOrEmpty(t)) return [];
            using var ctx = _factory.CreateDbContext();
            return ctx.Clients
                .AsNoTracking()
                .Where(c => c.IsActive)
                .AsEnumerable()
                .Where(c =>
                    (c.FirstName ?? "").Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    (c.LastName  ?? "").Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    $"{c.FirstName} {c.LastName}".Contains(t, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.LastName)
                .Take(20)
                .ToList();
        }

        // ── Alergias ─────────────────────────────────────────────────────────
        // ── Balance Movements ────────────────────────────────────────────────

        public void GuardarMovimientoBalance(ClientBalanceMovement mov)
        {
            using var ctx = _factory.CreateDbContext();
            ctx.ClientBalanceMovements.Add(mov);
            ctx.SaveChanges();
        }

        // Trae TODOS los movimientos de una venta (pagos + ajuste de saldado) por ReferenceId.
        // La columna legacy SaleId está NULL; el vínculo real es ReferenceId + ReferenceType='SALE'.
        public List<ClientBalanceMovement> ObtenerMovimientosPorVenta(int saleId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.ClientBalanceMovements
                .Where(m => m.ReferenceType == LedgerReferenceType.Sale && m.ReferenceId == saleId)
                .ToList();
        }
    }
}
