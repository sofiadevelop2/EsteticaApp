using CapaEntidad;
using System;
using System.Collections.Generic;

namespace CapaDeNegocio
{
    public interface IReportService
    {
        List<ReporteVentaDTO> ObtenerReporteVentas(DateTime desde, DateTime hasta, string? estado = null, bool? esConsumoInterno = null);
        ResumenVentasDTO ObtenerResumenVentas(DateTime desde, DateTime hasta);
        List<ReporteStockDTO> ObtenerReporteStock(string? filtro = null);
        List<ReporteStockDTO> ObtenerProductosBajoStock();
        List<ReporteStockDTO> ObtenerProductosPorVencer(int dias = 30);
        List<ReporteConsumoInternoDTO> ObtenerReporteConsumoInterno(DateTime desde, DateTime hasta, int? profesionalId = null);
        List<ProductoMasVendidoDTO> ObtenerProductosMasVendidos(DateTime desde, DateTime hasta, int top = 10);
        List<ReporteClienteDTO> ObtenerTopClientes(DateTime desde, DateTime hasta, int top = 10);
        List<ReporteClienteDTO> ObtenerClientesConDeuda();
    }
}
