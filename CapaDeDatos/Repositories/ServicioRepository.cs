using CapaDeDatos;
using CapaEntidad;
using Microsoft.EntityFrameworkCore;

public class ServicioRepository : IServicioRepository
{
    private readonly IDbContextFactory<SpaContext> _factory;
    public ServicioRepository(IDbContextFactory<SpaContext> factory) { _factory = factory; }

    public Service ObtenerPorId(int id)
    {
        using var ctx = _factory.CreateDbContext();
        return ctx.Services
            .AsNoTracking()
            .FirstOrDefault(s => s.ServiceId == id);
    }

    public List<Service> Listar(string busqueda, bool mostrarInactivos)
    {
        using var ctx = _factory.CreateDbContext();
        var query = ctx.Services.Include(s => s.Category).AsNoTracking().AsQueryable();

        if (!mostrarInactivos)
            query = query.Where(s => s.IsActive);
        else
            query = query.Where(s => !s.IsActive); // Mostrar solo inactivos cuando se marca el checkbox

        if (!string.IsNullOrEmpty(busqueda))
        {
            query = query.Where(s => s.Name.Contains(busqueda) || s.Category.Name.Contains(busqueda));
        }

        return query.OrderBy(s => s.Name).ToList();
    }

    public Service? BuscarPorNombreYCategoria(string nombre, int categoriaId, int excludeId)
    {
        using var ctx = _factory.CreateDbContext();
        return ctx.Services
            .AsNoTracking()
            .FirstOrDefault(s =>
                s.Name.ToLower() == nombre.ToLower() &&
                s.CategoryId == categoriaId &&
                s.ServiceId != excludeId);
    }

    public bool TieneActividad(int serviceId)
    {
        using var ctx = _factory.CreateDbContext();
        return ctx.Reservations.Any(r => r.ServiceId == serviceId)
            || ctx.SaleDetails.Any(d => d.ServiceId == serviceId);
    }

    public bool TieneReservasActivas(int serviceId)
    {
        using var ctx = _factory.CreateDbContext();
        return ctx.Reservations.Any(r =>
            r.ServiceId == serviceId &&
            !r.IsBlock &&
            r.Date >= DateTime.Today &&
            r.Status != ReservationStatus.Cancelado &&
            r.Status != ReservationStatus.Completado);
    }

    public bool CategoriaEnUso(int categoryId)
    {
        using var ctx = _factory.CreateDbContext();
        return ctx.Services.Any(s => s.CategoryId == categoryId);
    }

    public void Guardar(Service servicio)
    {
        using var ctx = _factory.CreateDbContext();
        if (servicio.ServiceId == 0)
        {
            ctx.Services.Add(servicio);
            ctx.SaveChanges();
        }
        else
        {
            var existing = ctx.Services.Find(servicio.ServiceId);
            if (existing == null)
                throw new InvalidOperationException($"Servicio con ID {servicio.ServiceId} no encontrado.");

            existing.Name             = servicio.Name;
            existing.CategoryId       = servicio.CategoryId;
            existing.DurationMinutes  = servicio.DurationMinutes;
            existing.Price            = servicio.Price;
            existing.Description      = servicio.Description;
            existing.RequiresConsent  = servicio.RequiresConsent;
            existing.IsActive         = servicio.IsActive;

            ctx.SaveChanges();
        }
    }

    public void CambiarEstado(int id)
    {
        using var ctx = _factory.CreateDbContext();
        var s = ctx.Services.Find(id);
        if (s != null) { s.IsActive = !s.IsActive; ctx.SaveChanges(); }
    }

    public void EliminarFisico(int id)
    {
        using var ctx = _factory.CreateDbContext();
        var ser = ctx.Services.Find(id);
        if (ser != null)
        {
            ctx.Services.Remove(ser);
            ctx.SaveChanges();
        }
    }

    public List<Service> ListarActivos()
    {
        using var ctx = _factory.CreateDbContext();
        return ctx.Services
                       .AsNoTracking()
                       .Where(s => s.IsActive)
                       .OrderBy(s => s.Name)
                       .ToList();
    }

}
