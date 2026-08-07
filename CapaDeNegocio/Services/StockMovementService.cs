using CapaDeDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace CapaDeNegocio.Services
{
    public class StockMovementService
    {
        private readonly StockMovementRepository _repo;
        private readonly ProductoRepository _prodRepo;
        private readonly IAuditService _auditService;
        private readonly UsuarioRepository _usuarioRepo;

        public event Action? OnMovementsChanged;

        public StockMovementService(StockMovementRepository repo, ProductoRepository prodRepo, IAuditService auditService, UsuarioRepository usuarioRepo)
        {
            _repo = repo;
            _prodRepo = prodRepo;
            _auditService = auditService;
            _usuarioRepo = usuarioRepo;
        }

        /// <summary>
        /// Resuelve el nombre visible del usuario para auditoría. Antes se hardcodeaba
        /// "Usuario", que rompía la trazabilidad. Fallback en cascada: FullName → Username → ID.
        /// </summary>
        private string ResolverNombreUsuario(int userId)
        {
            if (userId == 0) return "Sistema";
            try
            {
                var user = _usuarioRepo.GetById(userId);
                if (user == null) return $"Usuario ID {userId}";
                if (!string.IsNullOrWhiteSpace(user.FullName)) return user.FullName;
                return !string.IsNullOrWhiteSpace(user.Username) ? user.Username : $"Usuario ID {userId}";
            }
            catch
            {
                return $"Usuario ID {userId}";
            }
        }

        /// <summary>
        /// Obtiene el estado actual de un producto (stock actualizado)
        /// </summary>
        public Product? ObtenerProductoActual(int productId)
        {
            return _prodRepo.ObtenerPorId(productId);
        }

        // --- MÉTODOS DE REGISTRO (Iguales) ---
        public void RegistrarMovimiento(StockMovement mov)
        {
            if (mov.QuantityChange == 0) return;
            try
            {
                _repo.RegistrarMovimiento(mov);
                OnMovementsChanged?.Invoke();
                
                // Auditoría del movimiento
                var producto = _prodRepo.ObtenerPorId(mov.ProductId);
                string tipoMov = mov.QuantityChange > 0 ? "ENTRADA" : "SALIDA";
                string detalle = $"{tipoMov} de stock: {Math.Abs(mov.QuantityChange)} unidades";
                if (producto != null) detalle += $" - Producto: {producto.Name}";
                if (!string.IsNullOrEmpty(mov.Reason)) detalle += $" - Motivo: {mov.Reason}";
                
                _auditService.RegistrarLog(mov.UserId, ResolverNombreUsuario(mov.UserId), "Stock", tipoMov, detalle);
            }
            catch (Exception ex) { throw new Exception("Error: " + ex.Message); }
        }

        public void RegistrarEntrada(int prodId, int cantidad, string motivo, int userId)
        {
            if (cantidad <= 0) throw new Exception("La cantidad debe ser positiva.");
            var mov = new StockMovement { ProductId = prodId, QuantityChange = cantidad, Reason = motivo, UserId = userId, MovementDate = DateTime.Now };
            RegistrarMovimiento(mov);
        }

        public void RegistrarSalida(int prodId, int cantidad, string motivo, int userId)
        {
            if (cantidad <= 0) throw new Exception("La cantidad debe ser positiva.");
            var mov = new StockMovement { ProductId = prodId, QuantityChange = -cantidad, Reason = motivo, UserId = userId, MovementDate = DateTime.Now };
            RegistrarMovimiento(mov);
        }

        public void RegistrarAuditoria(StockMovement mov)
        {
            _repo.RegistrarAuditoria(mov);
            OnMovementsChanged?.Invoke();
        }

        public (StockMovement StockInfo, Product Product) DescontarStock(int productoId, int cantidad, int ventaId, int usuarioId, bool esAdmin = false, bool esConsumoInterno = false)
        {
            var producto = _prodRepo.ObtenerPorId(productoId);
            if (producto == null)
                throw new InvalidOperationException("Producto no encontrado.");

            if (producto.StockQuantity - cantidad < 0 && !esAdmin)
                throw new InvalidOperationException(
                    $"Stock insuficiente para '{producto.Name}'. " +
                    $"Stock actual: {producto.StockQuantity}.");

            var StockAnterior = producto.StockQuantity;
            var StockNuevo = StockAnterior - cantidad;

            var movimiento = new StockMovement
            {
                ProductId      = productoId,
                UserId         = usuarioId,
                QuantityChange = -cantidad,
                Reason         = esConsumoInterno ? $"Uso Interno - Venta #{ventaId}" : $"Venta #{ventaId}",
                MovementDate   = DateTime.Now,
                SaleId         = ventaId,
                Origin         = esConsumoInterno ? StockOrigin.ConsumoInterno : StockOrigin.Venta,
                StockBefore    = StockAnterior,
                StockAfter     = StockNuevo
            };

            // Movimiento + actualización de stock deben persistirse atómicamente.
            // TransactionScope.Required: si esto corre dentro de ProcesarVentaAsync,
            // se une a la transacción de la venta; si se llama suelto, crea la suya.
            // Síncrono → sin AsyncFlowOption (no hay await adentro).
            using (var scope = new TransactionScope())
            {
                RegistrarMovimiento(movimiento);

                // Actualizar stock del producto
                producto.StockQuantity = StockNuevo;
                _prodRepo.ActualizarProducto(producto);

                scope.Complete();
            }

            return (movimiento, producto);
        }

        /// <summary>
        /// Descuenta stock por consumo interno (uso profesional al completar una reserva).
        /// A diferencia de <see cref="DescontarStock"/>, NO bloquea si el stock queda en negativo —
        /// solo informa al llamador para que decida (regla de negocio: la atención no se puede
        /// interrumpir por falta de un producto en el sistema).
        /// </summary>
        public (bool stockSuficiente, string productName, int stockAfter) DescontarConsumoInterno(
            int productoId, int cantidad, int reservationId, string servicioName, int? professionalId, int userId)
        {
            var producto = _prodRepo.ObtenerPorId(productoId);
            if (producto == null)
                return (false, $"Producto ID {productoId}", 0);

            int stockAntes = producto.StockQuantity;
            int stockDespues = stockAntes - cantidad;
            bool stockOk = stockDespues >= 0;

            // "Prof. ID: N" con punto y espacio: el ReportService parsea este formato
            // con regex `Prof\. ID:\s*(\d+)` para resolver el nombre del profesional
            // y también para filtrar por profesional en el reporte de consumo interno.
            string profTag = professionalId.HasValue ? $" - Prof. ID: {professionalId}" : "";

            var mov = new StockMovement
            {
                ProductId      = productoId,
                UserId         = userId,
                QuantityChange = -cantidad,
                Reason         = $"Uso Interno - Reserva #{reservationId} - Servicio: {servicioName}{profTag}",
                MovementDate   = DateTime.Now,
                Origin         = StockOrigin.ConsumoInterno,
                StockBefore    = stockAntes,
                StockAfter     = stockDespues,
                SaleId         = null
            };

            // Movimiento + actualización de stock atómicos (mismo criterio que DescontarStock).
            // Sin transacción ambiente (AplicarConsumoInterno no la tiene) → crea la suya por
            // producto: encaja con el diseño no-bloqueante (cada producto en su try/catch).
            using (var scope = new TransactionScope())
            {
                RegistrarMovimiento(mov);

                producto.StockQuantity = stockDespues;
                _prodRepo.ActualizarProducto(producto);

                scope.Complete();
            }

            return (stockOk, producto.Name, stockDespues);
        }

        public List<StockMovement> FiltrarMovimientos(DateTime desde, DateTime hasta, string busqueda)
        {
            // Aseguramos el rango de fecha completo
            hasta = new DateTime(hasta.Year, hasta.Month, hasta.Day, 23, 59, 59);
            // La vista de Movimientos muestra SOLO salidas por venta: la lógica de
            // filtrado + join con Sale/Client vive en el repositorio (una sola query).
            return _repo.FiltrarMovimientos(desde, hasta, busqueda);
        }
    }
}
