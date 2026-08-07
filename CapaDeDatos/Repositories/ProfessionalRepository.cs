using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class ProfessionalRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public ProfessionalRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        public List<Professional> ListarActivos()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Professionals
                .Include(p => p.Services)
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.FirstName)
                .ToList();
        }

        // Listado general con filtros
        public List<Professional> Listar(string busqueda, bool mostrarInactivos)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.Professionals.Include(p => p.Services).AsNoTracking().AsQueryable();

            if (!mostrarInactivos) query = query.Where(p => p.IsActive);

            if (!string.IsNullOrEmpty(busqueda))
            {
                query = query.Where(p => p.FirstName.Contains(busqueda) ||
                                         p.LastName.Contains(busqueda) ||
                                         p.DNI.Contains(busqueda) ||
                                         (p.PhoneNumber != null && p.PhoneNumber.Contains(busqueda)) ||
                                         (p.Matricula != null && p.Matricula.Contains(busqueda)) ||
                                         (p.Email != null && p.Email.Contains(busqueda)));
            }

            return query.OrderBy(p => p.LastName).ToList();
        }

        public void Guardar(Professional prof, List<int> selectedServiceIds)
        {
            try
            {
                using var ctx = _factory.CreateDbContext();
                // Lógica para guardar profesional y su relación muchos a muchos con servicios
                var serviciosNuevos = ctx.Services.Where(s => selectedServiceIds.Contains(s.ServiceId)).ToList();

                if (prof.ProfessionalId == 0)
                {
                    prof.Services = serviciosNuevos;
                    ctx.Professionals.Add(prof);
                }
                else
                {
                    var profEnDb = ctx.Professionals.Include(p => p.Services)
                        .FirstOrDefault(p => p.ProfessionalId == prof.ProfessionalId);

                    if (profEnDb != null)
                    {
                        // Actualizar propiedades
                        ctx.Entry(profEnDb).CurrentValues.SetValues(prof);
                        profEnDb.Services.Clear();
                        foreach (var s in serviciosNuevos) profEnDb.Services.Add(s);
                    }
                }
                ctx.SaveChanges();
            }
            catch (Exception ex)
            {
                // Si hay error de tracking, intentar con un enfoque diferente
                if (ex.Message.Contains("tracking"))
                {
                    // Simplemente relanzar con un mensaje más claro
                    throw new Exception("Error de seguimiento de entidades. Esto puede ocurrir si la misma entidad se está modificando en múltiples lugares. Intente cerrar y volver a abrir el formulario.");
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
                    throw new Exception($"Error al guardar profesional: {mensajeError}");
                }
            }
        }

        public void CambiarEstado(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var p = ctx.Professionals.Find(id);
            if (p != null)
            {
                p.IsActive = !p.IsActive;
                ctx.SaveChanges();
            }
        }

        public void EliminarFisico(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var prof = ctx.Professionals.Find(id);
            if (prof != null)
            {
                ctx.Professionals.Remove(prof);
                ctx.SaveChanges();
            }
        }

        public Professional? ObtenerPorId(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Professionals.AsNoTracking().FirstOrDefault(p => p.ProfessionalId == id);
        }

        public bool TieneActividad(int professionalId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations.Any(r => r.ProfessionalId == professionalId);
        }

        public bool TieneReservasActivas(int professionalId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Reservations.Any(r =>
                r.ProfessionalId == professionalId &&
                !r.IsBlock &&
                r.Date >= DateTime.Today &&
                r.Status != ReservationStatus.Cancelado &&
                r.Status != ReservationStatus.Completado);
        }

        public Professional? BuscarPorDNI(string dni, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Professionals
                .AsNoTracking()
                .FirstOrDefault(p => p.DNI == dni && p.ProfessionalId != excludeId);
        }

        public Professional? BuscarPorMatricula(string matricula, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Professionals
                .AsNoTracking()
                .FirstOrDefault(p => p.Matricula.ToLower() == matricula.ToLower() && p.ProfessionalId != excludeId);
        }

        public Professional? BuscarPorEmail(string email, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Professionals
                .AsNoTracking()
                .FirstOrDefault(p => p.Email != null && p.Email.ToLower() == email.ToLower() && p.ProfessionalId != excludeId);
        }

        public Professional? BuscarPorTelefono(string telefono, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Professionals
                .AsNoTracking()
                .FirstOrDefault(p => p.PhoneNumber != null && p.PhoneNumber == telefono && p.ProfessionalId != excludeId);
        }
    }
}
