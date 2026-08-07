using CapaEntidad;
using Microsoft.EntityFrameworkCore;

namespace CapaDeDatos.Repositories
{
    public class ServiceProductRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public ServiceProductRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        /// <summary>
        /// Devuelve las asociaciones producto-servicio para un servicio dado,
        /// con el Product cargado (para exponer Name y StockQuantity en la UI).
        /// </summary>
        public List<ServiceProduct> ObtenerPorServicio(int serviceId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.ServiceProducts
                      .Include(sp => sp.Product)
                      .AsNoTracking()
                      .Where(sp => sp.ServiceId == serviceId)
                      .OrderBy(sp => sp.ServiceProductId)
                      .ToList();
        }

        /// <summary>
        /// Reemplaza en bloque las asociaciones del servicio: borra las actuales
        /// e inserta la lista nueva dentro de una transacción, igual al patrón
        /// de ProfessionalScheduleRepository.GuardarHorariosProfesional.
        /// </summary>
        public void Guardar(int serviceId, List<ServiceProduct> productos)
        {
            using var ctx = _factory.CreateDbContext();
            using var transaction = (ctx.Database.CurrentTransaction == null && System.Transactions.Transaction.Current == null)
                ? ctx.Database.BeginTransaction()
                : null;
            try
            {
                var actuales = ctx.ServiceProducts
                                  .Where(sp => sp.ServiceId == serviceId)
                                  .ToList();

                ctx.ServiceProducts.RemoveRange(actuales);

                if (productos != null && productos.Count > 0)
                {
                    foreach (var sp in productos)
                    {
                        // Aseguramos el ServiceId y que EF trate cada fila como nueva
                        sp.ServiceProductId = 0;
                        sp.ServiceId = serviceId;
                        // Anular nav props para evitar tracking cruzado
                        sp.Service = null;
                        sp.Product = null;
                    }
                    ctx.ServiceProducts.AddRange(productos);
                }

                ctx.SaveChanges();
                transaction?.Commit();
            }
            catch
            {
                transaction?.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Productos activos marcados para uso interno del salón.
        /// Alimenta el selector de la UI que asocia productos a un servicio.
        /// </summary>
        public List<Product> ObtenerProductosUsoInterno()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Products
                      .AsNoTracking()
                      .Where(p => p.IsActive && p.IsForInternalUse)
                      .OrderBy(p => p.Name)
                      .ToList();
        }
    }
}
