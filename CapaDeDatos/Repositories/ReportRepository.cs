using CapaEntidad;
using Microsoft.EntityFrameworkCore;

namespace CapaDeDatos
{
    public class ReportRepository : IReportRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public ReportRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        public List<Sale> ObtenerVentasConDetalles(DateTime desde, DateTime hasta)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Sales
                .Include(v => v.Client)
                .Include(v => v.User)
                .Include(v => v.SaleDetails)
                    .ThenInclude(d => d.Product)
                        .ThenInclude(p => p!.Category)
                .AsNoTracking()
                .Where(v => v.SaleDate >= desde && v.SaleDate <= hasta)
                .ToList();
        }

        public List<SalePayment> ObtenerPagosPorPeriodo(DateTime desde, DateTime hasta)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.SalePayments
                .AsNoTracking()
                .Where(p => p.PaymentDate >= desde && p.PaymentDate <= hasta)
                .ToList();
        }

        public List<Product> ObtenerProductosConCategoriaMarca()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .AsNoTracking()
                .ToList();
        }

        public List<StockMovement> ObtenerMovimientosUsoInterno(DateTime desde, DateTime hasta)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.StockMovements
                .Include(m => m.Product)
                .AsNoTracking()
                .Where(m => m.MovementDate >= desde && m.MovementDate <= hasta
                         && m.QuantityChange < 0
                         && (m.Origin == StockOrigin.ConsumoInterno
                             || (m.Reason != null && m.Reason.Contains("Uso Interno"))))
                .ToList();
        }

        public List<Sale> ObtenerVentasPendientesConCliente()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Sales
                .Include(v => v.Client)
                .AsNoTracking()
                .Where(v => v.Status == SaleStatus.Pendiente && v.ClientId.HasValue)
                .ToList();
        }

        public Client? ObtenerClientePorId(int clientId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Clients
                .AsNoTracking()
                .FirstOrDefault(c => c.ClientId == clientId);
        }

        public Professional? ObtenerProfesionalPorId(int profesionalId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Professionals
                .AsNoTracking()
                .FirstOrDefault(p => p.ProfessionalId == profesionalId);
        }
    }
}
