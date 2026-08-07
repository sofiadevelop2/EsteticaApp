using CapaDeDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Transactions;
using CapaDeNegocio.Services;

namespace CapaDeNegocio
{
    public class ProductoService
    {
        private readonly ProductoRepository _repo;
        private readonly CategoriaRepository _catRepo;
        private readonly StockMovementService _stockService;
        private readonly IAuditService _auditService;

        public event Action? OnProductosChanged;

        public ProductoService(ProductoRepository repo, CategoriaRepository catRepo, StockMovementService stockService, IAuditService auditService)
        {
            _repo = repo;
            _catRepo = catRepo;
            _stockService = stockService;
            _auditService = auditService;
        }

        public List<Product> BuscarProductos(string busqueda, bool mostrarInactivos, bool bajoStock, bool porVencer)
        {
            // CAMBIO: Usamos "Listar" que ya existe en tu repositorio y acepta los 4 filtros
            return _repo.Listar(busqueda, mostrarInactivos, bajoStock, porVencer);
        }

        // Método para buscar productos que se pueden vender al público
        public List<Product> BuscarProductosParaVenta(string termino)
        {
            return _repo.BuscarProductosParaVenta(termino);
        }

        // --- GESTIÓN (GUARDAR / ELIMINAR) ---

        public void GuardarProducto(Product p, int? currentUserId = null, string? currentUserName = null)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));

            // 1. Normalización
            p.Name    = FormatearGeneral(p.Name);
            p.Barcode = p.Barcode?.Trim().ToUpper();

            // 2. Formato
            ValidarFormato(p);

            // 3. Duplicados
            ValidarDuplicados(p);

            // 4. Lógica de stock inicial / ajuste
            int diferenciaStock = 0;
            if (p.ProductId > 0)
            {
                var anterior = _repo.ObtenerPorId(p.ProductId);
                if (anterior != null) diferenciaStock = p.StockQuantity - anterior.StockQuantity;
            }
            else
            {
                diferenciaStock = p.StockQuantity;
            }

            bool esNuevo = p.ProductId == 0;

            // Persistencia atómica: el Product y su StockMovement de ajuste deben guardarse
            // juntos. Síncrono → sin AsyncFlowOption (igual que DescontarStock). Para un alta,
            // Guardar(p) setea p.ProductId antes de que el movimiento lo use como FK; dentro
            // del mismo scope (multi-DbContext) la fila es visible → el FK se satisface.
            using (var scope = new TransactionScope())
            {
                _repo.Guardar(p);

                if (diferenciaStock != 0)
                {
                    var mov = new StockMovement
                    {
                        ProductId    = p.ProductId,
                        MovementDate = DateTime.Now,
                        QuantityChange = diferenciaStock,
                        StockBefore  = p.StockQuantity - diferenciaStock,
                        StockAfter   = p.StockQuantity,
                        Reason  = esNuevo ? "Carga Inicial" : "Ajuste Manual",
                        Origin  = esNuevo ? StockOrigin.CargaInicial : StockOrigin.Manual,
                        UserId  = currentUserId ?? 1
                    };
                    _stockService.RegistrarAuditoria(mov);
                }

                scope.Complete();
            }

            string accion = esNuevo ? "CREAR" : "EDITAR";
            string detalle = esNuevo
                ? $"Producto '{p.Name}' (Código: {p.Barcode}) creado. Stock: {p.StockQuantity}, Precio: ${p.SellPrice:N2}"
                : $"Producto '{p.Name}' (ID: {p.ProductId}, Código: {p.Barcode}) editado. Stock: {p.StockQuantity}, Precio: ${p.SellPrice:N2}";

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Productos", accion, detalle);
            OnProductosChanged?.Invoke();
        }

        private static void ValidarFormato(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Name))
                throw new ArgumentException("El nombre del producto es obligatorio.");
            if (p.CategoryId <= 0)
                throw new ArgumentException("La categoría es obligatoria.");
            if (p.BrandId <= 0)
                throw new ArgumentException("La marca es obligatoria.");
            if (p.FormatId <= 0)
                throw new ArgumentException("El formato es obligatorio.");
            if (string.IsNullOrWhiteSpace(p.Barcode))
                throw new ArgumentException("El código de barras es obligatorio.");
            if (p.SellPrice <= 0)
                throw new ArgumentException("El precio de venta debe ser mayor a cero.");
            if (p.CostPrice < 0)
                throw new ArgumentException("El precio de costo no puede ser negativo.");
            if (p.MinStock < 0)
                throw new ArgumentException("El stock mínimo no puede ser negativo.");
        }

        private void ValidarDuplicados(Product p)
        {
            var porNombre = _repo.BuscarPorNombre(p.Name, p.ProductId);
            if (porNombre != null)
            {
                string sufijo = porNombre.IsActive ? "" : " El registro existente está INACTIVO — actívelo en lugar de crear uno nuevo.";
                throw new InvalidOperationException($"Ya existe un producto con ese nombre.{sufijo}");
            }

            if (!string.IsNullOrWhiteSpace(p.Barcode))
            {
                var porBarcode = _repo.BuscarPorBarcode(p.Barcode, p.ProductId);
                if (porBarcode != null)
                {
                    string sufijo = porBarcode.IsActive ? "" : " El registro existente está INACTIVO — actívelo en lugar de crear uno nuevo.";
                    throw new InvalidOperationException($"Ya existe un producto con ese código de barras.{sufijo}");
                }
            }
        }

        public Product ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public void EliminarDefinitivo(int id, int? currentUserId = null, string? currentUserName = null)
        {
            var producto = _repo.ObtenerPorId(id);
            if (producto == null) return;

            if (_repo.TieneActividad(id))
                throw new InvalidOperationException(
                    $"No se puede eliminar '{producto.Name}' porque tiene ventas o movimientos de stock asociados.\n" +
                    "Use 'Desactivar' para ocultar el producto sin perder el historial.");

            string detalle = $"Producto '{producto.Name}' (ID: {id}, Código: {producto.Barcode}) eliminado permanentemente";
            detalle += $", Stock: {producto.StockQuantity}, Precio: ${producto.SellPrice:N2}";

            _repo.Eliminar(id);
            OnProductosChanged?.Invoke();

            _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Productos", "ELIMINAR", detalle);
        }

        public void CambiarEstadoProducto(int id, int? currentUserId = null, string? currentUserName = null)
        {
            var producto = _repo.ObtenerPorId(id);
            if (producto != null)
            {
                string estadoAnterior = producto.IsActive ? "Activo" : "Inactivo";
                producto.IsActive = !producto.IsActive;
                string estadoNuevo = producto.IsActive ? "Activo" : "Inactivo";
                
                _repo.CambiarEstado(id);
                OnProductosChanged?.Invoke();
                
                string detalle = $"Producto '{producto.Name}' (ID: {id}, Código: {producto.Barcode}) cambió de '{estadoAnterior}' a '{estadoNuevo}'";
                _auditService.RegistrarLog(currentUserId, currentUserName ?? "Sistema", "Productos", "CAMBIAR ESTADO", detalle);
            }
        }

        // --- AUXILIARES (CATEGORÍAS, MARCAS, FORMATOS) ---
        // Estos métodos delegan a sus repositorios correspondientes

        // Solo recortamos espacios: respetamos el casing que tipeó el usuario en Producto/Categoría/Marca/Formato.
        private string FormatearGeneral(string texto) => texto?.Trim() ?? "";

        public List<Category> ListarCategorias() => _catRepo.Listar(isForServices: false); // Solo categorías de PRODUCTOS
        public void GuardarCategoria(Category c)
        {
            c.Name = FormatearGeneral(c.Name);
            if (_repo.ExisteNombreCategoria(c.Name, c.CategoryId)) throw new Exception("Ya existe.");
            _catRepo.Guardar(c);
            OnProductosChanged?.Invoke();
        }
        public void EliminarCategoria(int id)
        {
            if (_repo.CategoriaEnUso(id))
                throw new InvalidOperationException("No se puede eliminar: hay productos que usan esta categoría.");
            _catRepo.Eliminar(id);
            OnProductosChanged?.Invoke();
        }

        public List<Brand> ListarMarcas() => _repo.ListarMarcas();
        public void GuardarMarca(Brand m)
        {
            m.Name = FormatearGeneral(m.Name);
            if (_repo.ExisteNombreMarca(m.Name, m.BrandId)) throw new Exception("Ya existe.");
            _repo.GuardarMarca(m);
            OnProductosChanged?.Invoke();
        }
        public void EliminarMarca(int id)
        {
            if (_repo.MarcaEnUso(id))
                throw new InvalidOperationException("No se puede eliminar: hay productos con esta marca.");
            _repo.EliminarMarca(id);
            OnProductosChanged?.Invoke();
        }

        public List<Format> ListarFormatos() => _repo.ListarFormatos();
        public void GuardarFormato(Format f)
        {
            f.Name = FormatearGeneral(f.Name);
            if (_repo.ExisteNombreFormato(f.Name, f.FormatId)) throw new Exception("Ya existe.");
            _repo.GuardarFormato(f);
            OnProductosChanged?.Invoke();
        }
        public void EliminarFormato(int id)
        {
            if (_repo.FormatoEnUso(id))
                throw new InvalidOperationException("No se puede eliminar: hay productos con este formato.");
            _repo.EliminarFormato(id);
            OnProductosChanged?.Invoke();
        }


        public void CrearMarca(string nombre) => GuardarMarca(new Brand { Name = nombre, IsActive = true });
        public void CrearFormato(string nombre) => GuardarFormato(new Format { Name = nombre, IsActive = true });

        // Métodos adicionales para el formulario de gestión auxiliar
        public List<Category> ObtenerCategoriasProductos() => _catRepo.Listar(isForServices: false);
        public List<Brand> ObtenerMarcas() => _repo.ListarMarcas();
        public List<Format> ObtenerFormatos() => _repo.ListarFormatos();

        public void CrearCategoria(string nombre, bool isForServices) 
        {
            var categoria = new Category 
            { 
                Name = nombre, 
                IsActive = true,
                IsForServices = isForServices
            };
            GuardarCategoria(categoria);
        }

        public void ActualizarCategoria(int id, string nombre)
        {
            var categoria = _catRepo.ObtenerPorId(id);
            if (categoria == null) throw new Exception("Categoría no encontrada");
            
            categoria.Name = nombre;
            GuardarCategoria(categoria);
        }

        public void ActualizarMarca(int id, string nombre)
        {
            var marca = _repo.ObtenerMarcaPorId(id);
            if (marca == null) throw new Exception("Marca no encontrada");
            
            marca.Name = nombre;
            GuardarMarca(marca);
        }

        public void ActualizarFormato(int id, string nombre)
        {
            var formato = _repo.ObtenerFormatoPorId(id);
            if (formato == null) throw new Exception("Formato no encontrado");
            
            formato.Name = nombre;
            GuardarFormato(formato);
        }
    }
}