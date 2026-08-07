using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaEntidad
{
    /// <summary>
    /// DTO para reporte de ventas consolidado por período
    /// </summary>
    public class ReporteVentaDTO
    {
        public int SaleId { get; set; }
        public string NumeroVenta { get; set; }
        public DateTime FechaVenta { get; set; }
        public string Cliente { get; set; }
        public decimal Total { get; set; }
        public decimal Pagado { get; set; }
        public string Estado { get; set; }
        public string MetodoPago { get; set; }
        public string Usuario { get; set; }
        public bool EsConsumoInterno { get; set; }
        public string Profesional { get; set; }
    }

    /// <summary>
    /// DTO para resumen de ventas (totales por período)
    /// </summary>
    public class ResumenVentasDTO
    {
        public decimal TotalVentas { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal TotalPendiente { get; set; }
        public int CantidadVentas { get; set; }
        public int CantidadPagadas { get; set; }
        public int CantidadPendientes { get; set; }
        public Dictionary<string, decimal> VentasPorMetodoPago { get; set; }
    }

    /// <summary>
    /// DTO para reporte de stock
    /// </summary>
    public class ReporteStockDTO
    {
        public int ProductId { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public string Marca { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal PrecioCompra { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public string EstadoStock { get; set; } // "OK", "BAJO", "SIN_STOCK", "POR_VENCER"
        public bool EsParaVenta { get; set; }
        public bool EsParaUsoInterno { get; set; }
    }

    /// <summary>
    /// DTO para reporte de consumo interno
    /// </summary>
    public class ReporteConsumoInternoDTO
    {
        public int MovimientoId { get; set; }
        public DateTime Fecha { get; set; }
        public string Profesional { get; set; }
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal CostoTotal { get; set; }
        public string Motivo { get; set; }
    }

    /// <summary>
    /// DTO para productos más vendidos
    /// </summary>
    public class ProductoMasVendidoDTO
    {
        public int ProductId { get; set; }
        public string NombreProducto { get; set; }
        public string Categoria { get; set; }
        public int CantidadVendida { get; set; }
        public decimal TotalVendido { get; set; }
        public decimal CostoTotal { get; set; }
        public decimal Ganancia { get; set; }
    }

    /// <summary>
    /// DTO para reporte de clientes (top compradores)
    /// </summary>
    public class ReporteClienteDTO
    {
        public int ClientId { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public int CantidadCompras { get; set; }
        public decimal TotalComprado { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal DeudaPendiente { get; set; }
        public DateTime? UltimaCompra { get; set; }
    }

    /// <summary>
    /// DTO para resumen de caja/ingresos
    /// </summary>
    public class ReporteCajaDTO
    {
        public DateTime Fecha { get; set; }
        public string Concepto { get; set; }
        public string Tipo { get; set; } // "INGRESO", "EGRESO"
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; }
        public string Usuario { get; set; }
        public string Descripcion { get; set; }
    }
}
