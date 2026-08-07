using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class StockMovementRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public StockMovementRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        /// <summary>
        /// Devuelve SOLO las salidas por venta (con Sale y Client incluidos para mostrar
        /// el cliente en la grilla). Los ajustes manuales y entradas de stock se persisten
        /// igual pero no se muestran en esta vista.
        /// </summary>
        public List<StockMovement> FiltrarMovimientos(DateTime desde, DateTime hasta, string busqueda)
        {
            using var ctx = _factory.CreateDbContext();

            var query = ctx.StockMovements
                .Include(m => m.Product)
                    .ThenInclude(p => p.Brand)
                .Include(m => m.Product)
                    .ThenInclude(p => p.Category)
                .Include(m => m.Product)
                    .ThenInclude(p => p.Format)
                .Include(m => m.User)
                .Include(m => m.Sale)
                    .ThenInclude(s => s!.Client)
                .AsNoTracking()
                .Where(m => m.MovementDate >= desde && m.MovementDate <= hasta)
                .Where(m => m.SaleId != null); // solo salidas por venta

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var lower = busqueda.Trim().ToLower();
                query = query.Where(m =>
                    (m.Product != null && m.Product.Name.ToLower().Contains(lower)) ||
                    (m.User != null && m.User.Username.ToLower().Contains(lower)) ||
                    (m.Sale != null && m.Sale.Client != null &&
                        (m.Sale.Client.FirstName.ToLower().Contains(lower) ||
                         m.Sale.Client.LastName.ToLower().Contains(lower)))
                );
            }

            return query.OrderByDescending(m => m.MovementDate).ToList();
        }

        public void RegistrarMovimiento(StockMovement mov)
        {
            using var ctx = _factory.CreateDbContext();
            var producto = ctx.Products.Find(mov.ProductId);
            if (producto == null) throw new Exception("El producto no existe.");

            // producto ya está trackeado por Find(). Modificar StockQuantity en memoria
            // dispara change detection: SaveChanges emite UPDATE solo de esta columna.
            producto.StockQuantity += mov.QuantityChange;

            // Anular nav props del movimiento para evitar tracking recursivo
            // si el caller hubiera poblado mov.Product o mov.User.
            mov.Product = null;
            mov.User = null;

            ctx.StockMovements.Add(mov);
            ctx.SaveChanges();
        }

        public void RegistrarAuditoria(StockMovement mov)
        {
            using var ctx = _factory.CreateDbContext();
            ctx.StockMovements.Add(mov);
            ctx.SaveChanges();
        }
    }
}