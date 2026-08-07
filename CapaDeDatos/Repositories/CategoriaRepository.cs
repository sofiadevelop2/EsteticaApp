using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;
        public CategoriaRepository(IDbContextFactory<SpaContext> factory) { _factory = factory; }

        public void Guardar(Category categoria)
        {
            using var ctx = _factory.CreateDbContext();
            if (categoria.CategoryId == 0)
            {
                ctx.Categories.Add(categoria);
                ctx.SaveChanges();
            }
            else
            {
                // Buscar la categoría existente para evitar problemas de tracking
                var existingCategory = ctx.Categories.Find(categoria.CategoryId);
                if (existingCategory == null)
                    throw new InvalidOperationException($"Categoría con ID {categoria.CategoryId} no encontrada");

                existingCategory.Name = categoria.Name;
                existingCategory.IsActive = categoria.IsActive;
                existingCategory.IsForServices = categoria.IsForServices;

                ctx.SaveChanges();
            }
        }

        public void Eliminar(int id)
        {
            using var ctx = _factory.CreateDbContext();
            // Validar si tiene servicios asociados antes de borrar
            bool tieneServicios = ctx.Services.Any(s => s.CategoryId == id);
            if (tieneServicios)
                throw new System.Exception("No se puede eliminar porque hay servicios asociados.");

            var cat = ctx.Categories.Find(id);
            if (cat != null)
            {
                ctx.Categories.Remove(cat);
                ctx.SaveChanges();
            }
        }
        public List<Category> Listar(bool? isForServices = null)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.Categories.AsNoTracking();

            if (isForServices.HasValue)
                query = query.Where(c => c.IsForServices == isForServices.Value);

            return query.OrderBy(c => c.Name).ToList();
        }

        public Category? ObtenerPorId(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Categories.AsNoTracking().FirstOrDefault(c => c.CategoryId == id);
        }
    }
}