using CapaDeDatos;
using CapaEntidad;
using System.Text.RegularExpressions;

namespace CapaDeNegocio
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _reportRepository;

        public ReportService(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository ?? throw new ArgumentNullException(nameof(reportRepository));
        }

        #region REPORTE DE VENTAS

        public List<ReporteVentaDTO> ObtenerReporteVentas(DateTime desde, DateTime hasta, string? estado = null, bool? esConsumoInterno = null)
        {
            hasta = new DateTime(hasta.Year, hasta.Month, hasta.Day, 23, 59, 59);

            var ventas = _reportRepository.ObtenerVentasConDetalles(desde, hasta);

            IEnumerable<Sale> query = ventas;

            if (!string.IsNullOrEmpty(estado) && estado != "TODOS")
                query = query.Where(v => v.Status == estado);

            if (esConsumoInterno.HasValue)
                query = query.Where(v => v.IsInternalSale == esConsumoInterno.Value);

            return query.OrderByDescending(v => v.SaleDate)
                .Select(v => new ReporteVentaDTO
                {
                    SaleId = v.SaleId,
                    NumeroVenta = v.NumeroVenta ?? "N/A",
                    FechaVenta = v.SaleDate ?? DateTime.MinValue,
                    Cliente = v.Client?.FullName ?? "CONSUMIDOR FINAL",
                    Total = v.TotalAmount,
                    Pagado = v.AmountPaid.GetValueOrDefault(),
                    Estado = v.Status ?? "DESCONOCIDO",
                    MetodoPago = v.PaymentMethod ?? "-",
                    Usuario = v.User?.Username ?? "-",
                    EsConsumoInterno = v.IsInternalSale,
                    Profesional = v.ProfessionalId.HasValue ? $"ID: {v.ProfessionalId}" : "-"
                }).ToList();
        }

        public ResumenVentasDTO ObtenerResumenVentas(DateTime desde, DateTime hasta)
        {
            hasta = new DateTime(hasta.Year, hasta.Month, hasta.Day, 23, 59, 59);

            var ventas = _reportRepository.ObtenerVentasConDetalles(desde, hasta);
            var pagos = _reportRepository.ObtenerPagosPorPeriodo(desde, hasta);

            // Auto-abono de deudas (carrito): la deuda saldada se registra DOS veces — como
            // linea de detalle con OriginalSaleId en la venta NUEVA (infla TotalAmount) y como
            // SalePayment REASIGNACION_DEUDA en la VIEJA (infla AmountPaid y el desglose por
            // metodo). Es plata ya cobrada en la venta nueva, no un cobro nuevo -> se EXCLUYE de
            // las tres cifras para no contarla dos veces. Ver parte (c) del refactor PaymentMethod.
            var idsVentas = ventas.Select(v => v.SaleId).ToHashSet();
            decimal reasignacionEnVentas = pagos
                .Where(p => p.PaymentMethod == SalePaymentMethod.ReasignacionDeuda && idsVentas.Contains(p.SaleId))
                .Sum(p => p.Amount);

            return new ResumenVentasDTO
            {
                TotalVentas = ventas.Sum(v => v.TotalAmount
                    - v.SaleDetails.Where(d => d.OriginalSaleId.HasValue).Sum(d => d.SubTotal)),
                TotalPagado = ventas.Sum(v => v.AmountPaid.GetValueOrDefault()) - reasignacionEnVentas,
                TotalPendiente = ventas.Where(v => v.Status == SaleStatus.Pendiente).Sum(v => v.TotalAmount - v.AmountPaid.GetValueOrDefault()),
                CantidadVentas = ventas.Count,
                CantidadPagadas = ventas.Count(v => v.Status == SaleStatus.Pagado),
                CantidadPendientes = ventas.Count(v => v.Status == SaleStatus.Pendiente),
                VentasPorMetodoPago = pagos
                    .Where(p => p.PaymentMethod != SalePaymentMethod.ReasignacionDeuda)
                    .GroupBy(p => p.PaymentMethod ?? "OTRO")
                    .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount))
            };
        }

        #endregion

        #region REPORTE DE STOCK

        public List<ReporteStockDTO> ObtenerReporteStock(string? filtro = null)
        {
            var productos = _reportRepository.ObtenerProductosConCategoriaMarca();

            IEnumerable<Product> query = productos;

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                var lower = filtro.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(lower) ||
                    (p.Barcode != null && p.Barcode.ToLower().Contains(lower)));
            }

            return query.Select(p => new ReporteStockDTO
            {
                ProductId = p.ProductId,
                Nombre = p.Name,
                Categoria = p.Category?.Name ?? "Sin categoría",
                Marca = p.Brand?.Name ?? "Sin marca",
                StockActual = p.StockQuantity,
                StockMinimo = p.MinStock,
                PrecioVenta = p.SellPrice,
                PrecioCompra = p.CostPrice,
                FechaVencimiento = p.ExpiryDate,
                EstadoStock = DeterminarEstadoStock(p.StockQuantity, p.MinStock, p.ExpiryDate),
                EsParaVenta = p.IsForSale,
                EsParaUsoInterno = p.IsForInternalUse
            }).ToList();
        }

        private static string DeterminarEstadoStock(int stock, int minStock, DateTime? vencimiento)
        {
            if (stock <= 0) return "SIN_STOCK";
            if (stock <= minStock) return "BAJO";
            if (vencimiento.HasValue && vencimiento.Value <= DateTime.Now.AddDays(30)) return "POR_VENCER";
            return "OK";
        }

        public List<ReporteStockDTO> ObtenerProductosBajoStock()
        {
            return ObtenerReporteStock()
                .Where(p => p.StockActual <= p.StockMinimo)
                .OrderBy(p => p.StockActual)
                .ToList();
        }

        public List<ReporteStockDTO> ObtenerProductosPorVencer(int dias = 30)
        {
            var fechaLimite = DateTime.Now.AddDays(dias);
            return ObtenerReporteStock()
                .Where(p => p.FechaVencimiento.HasValue && p.FechaVencimiento.Value <= fechaLimite)
                .OrderBy(p => p.FechaVencimiento)
                .ToList();
        }

        #endregion

        #region REPORTE DE CONSUMO INTERNO

        public List<ReporteConsumoInternoDTO> ObtenerReporteConsumoInterno(DateTime desde, DateTime hasta, int? profesionalId = null)
        {
            hasta = new DateTime(hasta.Year, hasta.Month, hasta.Day, 23, 59, 59);

            var movimientos = _reportRepository.ObtenerMovimientosUsoInterno(desde, hasta);

            IEnumerable<StockMovement> query = movimientos;

            if (profesionalId.HasValue)
                query = query.Where(m => m.Reason != null && m.Reason.Contains($"Prof. ID: {profesionalId.Value}"));

            return query.OrderByDescending(m => m.MovementDate)
                .Select(m => new ReporteConsumoInternoDTO
                {
                    MovimientoId = m.MovementId,
                    Fecha = m.MovementDate,
                    Profesional = ExtraerProfesionalDeMotivo(m.Reason),
                    Producto = m.Product?.Name ?? "Producto desconocido",
                    Cantidad = Math.Abs(m.QuantityChange),
                    CostoTotal = Math.Abs(m.QuantityChange) * (m.Product?.CostPrice ?? 0),
                    Motivo = m.Reason ?? "-"
                }).ToList();
        }

        private string ExtraerProfesionalDeMotivo(string? motivo)
        {
            if (string.IsNullOrEmpty(motivo)) return "Desconocido";
            var match = Regex.Match(motivo, @"Prof\. ID:\s*(\d+)");
            if (match.Success)
            {
                var profId = int.Parse(match.Groups[1].Value);
                var prof = _reportRepository.ObtenerProfesionalPorId(profId);
                return prof?.FullName ?? $"Profesional ID {profId}";
            }
            return "Desconocido";
        }

        #endregion

        #region PRODUCTOS MÁS VENDIDOS

        public List<ProductoMasVendidoDTO> ObtenerProductosMasVendidos(DateTime desde, DateTime hasta, int top = 10)
        {
            hasta = new DateTime(hasta.Year, hasta.Month, hasta.Day, 23, 59, 59);

            var ventas = _reportRepository.ObtenerVentasConDetalles(desde, hasta);

            var detalles = ventas
                .SelectMany(v => v.SaleDetails)
                .Where(d => d.ProductId.HasValue)
                .ToList();

            return detalles
                .GroupBy(d => d.ProductId!.Value)
                .Select(g =>
                {
                    var producto = g.First().Product;
                    var cantidad = g.Sum(d => d.Quantity);
                    var total = g.Sum(d => d.SubTotal);
                    var costo = cantidad * (producto?.CostPrice ?? 0);
                    return new ProductoMasVendidoDTO
                    {
                        ProductId = g.Key,
                        NombreProducto = producto?.Name ?? "Producto eliminado",
                        Categoria = producto?.Category?.Name ?? "-",
                        CantidadVendida = cantidad,
                        TotalVendido = total,
                        CostoTotal = costo,
                        Ganancia = total - costo
                    };
                })
                .OrderByDescending(p => p.CantidadVendida)
                .Take(top)
                .ToList();
        }

        #endregion

        #region REPORTE DE CLIENTES

        public List<ReporteClienteDTO> ObtenerTopClientes(DateTime desde, DateTime hasta, int top = 10)
        {
            hasta = new DateTime(hasta.Year, hasta.Month, hasta.Day, 23, 59, 59);

            var ventas = _reportRepository.ObtenerVentasConDetalles(desde, hasta)
                .Where(v => v.ClientId.HasValue)
                .ToList();

            return ventas
                .GroupBy(v => v.ClientId!.Value)
                .Select(g =>
                {
                    var cliente = _reportRepository.ObtenerClientePorId(g.Key);
                    return new ReporteClienteDTO
                    {
                        ClientId = g.Key,
                        Nombre = cliente?.FullName ?? "Cliente eliminado",
                        Telefono = cliente?.PhoneNumber ?? "-",
                        CantidadCompras = g.Count(),
                        TotalComprado = g.Sum(v => v.TotalAmount),
                        TotalPagado = g.Sum(v => v.AmountPaid.GetValueOrDefault()),
                        DeudaPendiente = g.Sum(v => v.TotalAmount - v.AmountPaid.GetValueOrDefault()),
                        UltimaCompra = g.Max(v => v.SaleDate)
                    };
                })
                .OrderByDescending(c => c.TotalComprado)
                .Take(top)
                .ToList();
        }

        public List<ReporteClienteDTO> ObtenerClientesConDeuda()
        {
            var ventasPendientes = _reportRepository.ObtenerVentasPendientesConCliente();

            return ventasPendientes
                .GroupBy(v => v.ClientId!.Value)
                .Select(g =>
                {
                    var cliente = _reportRepository.ObtenerClientePorId(g.Key);
                    return new ReporteClienteDTO
                    {
                        ClientId = g.Key,
                        Nombre = cliente?.FullName ?? "Cliente eliminado",
                        Telefono = cliente?.PhoneNumber ?? "-",
                        CantidadCompras = g.Count(),
                        TotalComprado = g.Sum(v => v.TotalAmount),
                        TotalPagado = g.Sum(v => v.AmountPaid.GetValueOrDefault()),
                        DeudaPendiente = g.Sum(v => v.TotalAmount - v.AmountPaid.GetValueOrDefault()),
                        UltimaCompra = g.Max(v => v.SaleDate)
                    };
                })
                .Where(c => c.DeudaPendiente > 0)
                .OrderByDescending(c => c.DeudaPendiente)
                .ToList();
        }

        #endregion
    }
}
