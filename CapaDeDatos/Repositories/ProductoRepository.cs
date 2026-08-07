using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public ProductoRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        public void Guardar(Product p)
        {
            using var ctx = _factory.CreateDbContext();
            if (p.ProductId == 0)
            {
                ctx.Products.Add(p);
                ctx.SaveChanges();
            }
            else
            {
                // Buscar el producto existente para evitar problemas de tracking
                var existingProduct = ctx.Products.Find(p.ProductId);
                if (existingProduct == null)
                    throw new InvalidOperationException($"Producto con ID {p.ProductId} no encontrado");

                // Actualizar solo los campos necesarios
                existingProduct.Name = p.Name;
                existingProduct.Barcode = p.Barcode;
                existingProduct.CategoryId = p.CategoryId;
                existingProduct.BrandId = p.BrandId;
                existingProduct.FormatId = p.FormatId;
                existingProduct.SellPrice = p.SellPrice;
                existingProduct.CostPrice = p.CostPrice;
                existingProduct.StockQuantity = p.StockQuantity;
                existingProduct.MinStock = p.MinStock;
                existingProduct.ExpiryDate = p.ExpiryDate;
                existingProduct.IsActive = p.IsActive;
                existingProduct.IsForSale = p.IsForSale;
                existingProduct.IsForInternalUse = p.IsForInternalUse;

                ctx.SaveChanges();
            }
        }

        public void CambiarEstado(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var producto = ctx.Products.Find(id);
            if (producto != null)
            {
                producto.IsActive = !producto.IsActive;
                ctx.SaveChanges();
            }
        }

        public bool TieneActividad(int productId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.SaleDetails.Any(d => d.ProductId == productId)
                || ctx.StockMovements.Any(m => m.ProductId == productId);
        }

        public void Eliminar(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var producto = ctx.Products.Find(id);
            if (producto != null)
            {
                ctx.Products.Remove(producto);
                ctx.SaveChanges();
            }
        }

        public List<Brand> ListarMarcas()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Brands.AsNoTracking().Where(x => x.IsActive).OrderBy(m => m.Name).ToList();
        }

        public void GuardarMarca(Brand m)
        {
            using var ctx = _factory.CreateDbContext();
            if (m.BrandId == 0)
            {
                // Nueva: dejar que SQL Server autogenere el BrandId (columna IDENTITY).
                ctx.Brands.Add(m);
            }
            else
            {
                // Edición: buscar el existing para evitar IDENTITY_INSERT y problemas de tracking.
                var existing = ctx.Brands.Find(m.BrandId)
                    ?? throw new InvalidOperationException($"Marca con ID {m.BrandId} no encontrada");
                existing.Name = m.Name;
                existing.IsActive = m.IsActive;
            }
            ctx.SaveChanges();
        }

        public void EliminarMarca(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var marca = ctx.Brands.Find(id);
            if (marca != null)
            {
                // Soft delete (recomendado) o Hard delete según tu lógica.
                // Aquí uso Hard Delete como pediste en el código original,
                // pero lo ideal sería marca.IsActive = false;
                ctx.Brands.Remove(marca);
                ctx.SaveChanges();
            }
        }

        public List<Format> ListarFormatos()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Formats.AsNoTracking().Where(x => x.IsActive).OrderBy(f => f.Name).ToList();
        }

        public void GuardarFormato(Format f)
        {
            using var ctx = _factory.CreateDbContext();
            if (f.FormatId == 0)
            {
                // Nueva: dejar que SQL Server autogenere el FormatId (columna IDENTITY).
                ctx.Formats.Add(f);
            }
            else
            {
                // Edición: buscar el existing para evitar IDENTITY_INSERT y problemas de tracking.
                var existing = ctx.Formats.Find(f.FormatId)
                    ?? throw new InvalidOperationException($"Formato con ID {f.FormatId} no encontrado");
                existing.Name = f.Name;
                existing.IsActive = f.IsActive;
            }
            ctx.SaveChanges();
        }

        public void EliminarFormato(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var formato = ctx.Formats.Find(id);
            if (formato != null)
            {
                ctx.Formats.Remove(formato);
                ctx.SaveChanges();
            }
        }

        public List<Product> Listar(string busqueda, bool mostrarInactivos, bool soloBajoStock, bool soloPorVencer)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Format)
                .AsQueryable();

            if (!mostrarInactivos)
                query = query.Where(p => p.IsActive);
            else
                query = query.Where(p => !p.IsActive); // Mostrar solo inactivos cuando se marca el checkbox

            if (!string.IsNullOrEmpty(busqueda))
                query = query.Where(p => p.Name.Contains(busqueda) || p.Barcode == busqueda || (p.Brand != null && p.Brand.Name.Contains(busqueda)) || (p.Category != null && p.Category.Name.Contains(busqueda)));

            if (soloBajoStock)
                query = query.Where(p => p.StockQuantity <= p.MinStock);

            if (soloPorVencer)
            {
                var limite = DateTime.Now.Date.AddDays(30);
                query = query.Where(p => p.ExpiryDate != null && p.ExpiryDate <= limite);
            }

            return query.OrderBy(p => p.Name).AsNoTracking().ToList();
        }

        public bool CategoriaEnUso(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Products.Any(p => p.CategoryId == id);
        }

        public bool MarcaEnUso(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Products.Any(p => p.BrandId == id);
        }

        public bool FormatoEnUso(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Products.Any(p => p.FormatId == id);
        }

        public bool ExisteNombreMarca(string nombre, int idExcluir)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Brands.Any(m => m.Name.ToLower() == nombre.ToLower() && m.BrandId != idExcluir);
        }

        public bool ExisteNombreFormato(string nombre, int idExcluir)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Formats.Any(f => f.Name.ToLower() == nombre.ToLower() && f.FormatId != idExcluir);
        }

        public bool ExisteNombreCategoria(string nombre, int idExcluir)
        {
            using var ctx = _factory.CreateDbContext();
            // Usamos el contexto de categorías o el de productos según tu arquitectura
            return ctx.Categories.Any(c =>
                c.Name.ToLower() == nombre.ToLower() &&
                c.CategoryId != idExcluir);
        }

        public Product ObtenerPorId(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Format)
                .FirstOrDefault(p => p.ProductId == id);
        }

        // Método para buscar productos que se pueden vender al público
        public List<Product> BuscarProductosParaVenta(string termino)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Format)
                .Where(p => p.IsActive == true
                         && p.IsForSale == true
                         && (p.Name.Contains(termino) || p.Barcode == termino))
                .ToList();
        }

        public Product? BuscarPorNombre(string nombre, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Products
                .AsNoTracking()
                .FirstOrDefault(p =>
                    p.Name.ToLower() == nombre.ToLower() &&
                    p.ProductId != excludeId);
        }

        public Product? BuscarPorBarcode(string barcode, int excludeId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Products
                .AsNoTracking()
                .FirstOrDefault(p =>
                    p.Barcode != null &&
                    p.Barcode == barcode &&
                    p.ProductId != excludeId);
        }

        public void ActualizarProducto(Product p)
        {
            using var ctx = _factory.CreateDbContext();
            var dbProducto = ctx.Products.Find(p.ProductId);
            if (dbProducto == null) throw new InvalidOperationException($"Producto {p.ProductId} no encontrado.");

            // Con factory cada llamada crea un contexto fresco, así que dbProducto nunca es la misma
            // instancia que p. Copia campo a campo para persistir los cambios.
            dbProducto.Barcode          = p.Barcode;
            dbProducto.Name             = p.Name;
            dbProducto.CategoryId       = p.CategoryId;
            dbProducto.BrandId          = p.BrandId;
            dbProducto.FormatId         = p.FormatId;
            dbProducto.SellPrice        = p.SellPrice;
            dbProducto.CostPrice        = p.CostPrice;
            dbProducto.StockQuantity    = p.StockQuantity;
            dbProducto.MinStock         = p.MinStock;
            dbProducto.ExpiryDate       = p.ExpiryDate;
            dbProducto.IsActive         = p.IsActive;
            dbProducto.IsForSale        = p.IsForSale;
            dbProducto.IsForInternalUse = p.IsForInternalUse;

            ctx.SaveChanges();
        }

        public Brand? ObtenerMarcaPorId(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Brands.Find(id);
        }

        public Format? ObtenerFormatoPorId(int id)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Formats.Find(id);
        }
    }
}
