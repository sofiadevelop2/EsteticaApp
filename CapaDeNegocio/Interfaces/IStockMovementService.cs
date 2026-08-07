using CapaEntidad;
using System;
using System.Collections.Generic;

namespace CapaDeNegocio
{
    public interface IStockMovementService
    {
        Product? ObtenerProductoActual(int productId);
        void RegistrarMovimiento(StockMovement mov);
        void RegistrarEntrada(int prodId, int cantidad, string motivo, int userId);
        void RegistrarSalida(int prodId, int cantidad, string motivo, int userId);
        void RegistrarAuditoria(StockMovement mov);
        List<StockMovement> FiltrarMovimientos(DateTime desde, DateTime hasta, string busqueda);
        event Action OnMovementsChanged;
    }
}
