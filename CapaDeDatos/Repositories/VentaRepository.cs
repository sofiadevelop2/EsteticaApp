using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class VentaRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public VentaRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        // --- MÉTODO CORREGIDO QUE FALTABA ---
        // Este es el que usa SalePaymentService
        public Sale ObtenerPorId(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Sales
                .Include(s => s.Client)
                .Include(s => s.SaleDetails)
                .Include(s => s.Payments)
                .FirstOrDefault(s => s.SaleId == id);
        }
        // ------------------------------------

        // Mantengo este por compatibilidad si lo usas en otro lado
        public Sale GetById(int id) => ObtenerPorId(id);

        public Sale ObtenerVentaConDetalles(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Sales
                .Include(v => v.Client)
                .Include(v => v.User)
                .Include(v => v.SaleDetails)
                    .ThenInclude(d => d.Product)
                .Include(v => v.Payments)
                .FirstOrDefault(v => v.SaleId == id);
        }

        // --- LÓGICA DE BÚSQUEDA ---
        public List<ItemVentaDTO> BuscarItems(string busqueda)
        {
            busqueda = busqueda?.ToLower() ?? "";

            using var ctx = _factory.CreateDbContext();
            // 1. Productos
            // Nota: NO filtramos por StockQuantity. Productos con stock 0 o negativo
            // aparecen en la búsqueda pero se bloquean al agregar (regla de negocio en frmVentaCarrito).
            var productos = ctx.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.IsForSale && (p.Name.ToLower().Contains(busqueda) || p.Barcode.Contains(busqueda)))
                .Select(p => new ItemVentaDTO
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    Price = p.SellPrice,
                    Type = "Producto",
                    Stock = p.StockQuantity,
                    MinStock = p.MinStock,
                    ExpiryDate = p.ExpiryDate,
                    Category = p.Category != null ? p.Category.Name : "General"
                }).ToList();

            // 2. Servicios
            var servicios = ctx.Services
                .Include(s => s.Category)
                .Where(s => s.IsActive && s.Name.ToLower().Contains(busqueda))
                .Select(s => new ItemVentaDTO
                {
                    Id = s.ServiceId,
                    Name = s.Name,
                    Description = s.Description ?? "",
                    Price = s.Price,
                    Type = "Servicio",
                    Stock = 9999,
                    Category = s.Category != null ? s.Category.Name : "General",
                    Duration = s.DurationMinutes
                }).ToList();

            productos.AddRange(servicios);
            return productos.OrderBy(x => x.Name).ToList();
        }

        // --- LÓGICA DE GUARDADO ---
        public int CrearVenta(Sale venta, List<SaleDetail> detalles)
        {
            try
            {
                using var ctx = _factory.CreateDbContext();
                using var transaction = (ctx.Database.CurrentTransaction == null && System.Transactions.Transaction.Current == null)
                    ? ctx.Database.BeginTransaction()
                    : null;

                // Evitar trackeo recursivo de navigation properties ya cargadas en el contexto
                venta.Client = null;
                venta.User = null;

                ctx.Sales.Add(venta);
                ctx.SaveChanges();

                foreach (var det in detalles)
                {
                    det.SaleId = venta.SaleId;
                    det.Product = null;
                    det.Sale = null;
                    ctx.SaleDetails.Add(det);
                }
                ctx.SaveChanges();
                transaction?.Commit();
                return venta.SaleId;
            }
            catch (Exception ex)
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
                throw new Exception($"Error al crear venta: {mensajeError}");
            }
        }

        public void RegistrarPago(SalePayment pago)
        {
            try
            {
                pago.Sale = null;
                pago.User = null;

                using var ctx = _factory.CreateDbContext();
                ctx.SalePayments.Add(pago);
                ctx.SaveChanges();
            }
            catch (Exception ex)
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
                throw new Exception($"Error al registrar pago: {mensajeError}");
            }
        }

        public void ActualizarEstadoVenta(Sale venta)
        {
            try
            {
                using var ctx = _factory.CreateDbContext();
                var dbVenta = ctx.Sales.Find(venta.SaleId);
                if (dbVenta == null) throw new InvalidOperationException($"Venta {venta.SaleId} no encontrada.");

                dbVenta.Status = venta.Status;
                dbVenta.AmountPaid = venta.AmountPaid;
                dbVenta.TicketPath = venta.TicketPath ?? dbVenta.TicketPath;

                ctx.SaveChanges();
            }
            catch (Exception ex)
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
                throw new Exception($"Error al actualizar estado de venta: {mensajeError}");
            }
        }

        public List<Sale> ObtenerVentasPorFiltro(DateTime desde, DateTime hasta, string busqueda)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.Sales
                .AsNoTracking()
                .Include(s => s.Client)
                .Include(s => s.User)
                .Include(s => s.SaleDetails)
                .Include(s => s.Payments)
                .Where(s => s.SaleDate >= desde && s.SaleDate <= hasta);

            if (!string.IsNullOrEmpty(busqueda))
            {
                busqueda = busqueda.ToLower();
                query = query.Where(s =>
                    (s.NumeroVenta != null && s.NumeroVenta.Contains(busqueda)) ||
                    (s.Client != null && (s.Client.FirstName.ToLower().Contains(busqueda) || s.Client.LastName.ToLower().Contains(busqueda)))
                );
            }

            return query.OrderByDescending(s => s.SaleDate).ToList();
        }

        public List<Sale> ObtenerPorCliente(int clientId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Sales
                .Include(s => s.Client)
                .Include(s => s.User)
                .Include(s => s.SaleDetails)
                    .ThenInclude(d => d.Product)
                .Include(s => s.Payments)
                .Where(s => s.ClientId == clientId)
                .OrderByDescending(s => s.SaleDate)
                .ToList();
        }

        // Pagos por rango de PaymentDate. Usado por Historial de Caja para computar la
        // composición de cobros por sesión (Opción B), filtrando por ventana [OpenDate, CloseDate).
        public List<SalePayment> ObtenerPagosPorRango(DateTime desde, DateTime hasta)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.SalePayments
                .AsNoTracking()
                .Where(p => p.PaymentDate >= desde && p.PaymentDate <= hasta)
                .ToList();
        }

        // DECISIÓN DE DISEÑO (matiz pre-flight anulación de venta):
        // La pertenencia venta↔turno se determina por FECHA (SaleDate >= OpenDate de la
        // sesión abierta), NO por un FK explícito SessionId en Sales. Es correcto porque
        // el sistema asume UNA única sesión de caja activa por vez (GetAnyOpenSessionAsync
        // es una búsqueda global, no por terminal). Si en el futuro AMELIA pasa a soportar
        // múltiples cajas/terminales en simultáneo, esto debe reemplazarse por un FK
        // SessionId en Sales (asignado al crear la venta) y comparar por ese FK.
        public bool VentaPerteneceASesionCaja(int saleId, int sessionId)
        {
            using var ctx = _factory.CreateDbContext();
            var sesion = ctx.CashRegisterSessions
                .AsNoTracking()
                .FirstOrDefault(s => s.SessionId == sessionId);
            if (sesion == null) return false;

            var venta = ctx.Sales
                .AsNoTracking()
                .FirstOrDefault(s => s.SaleId == saleId);
            if (venta == null) return false;

            return venta.SaleDate.HasValue && venta.SaleDate.Value >= sesion.OpenDate;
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
    }
}
