namespace CapaEntidad
{
    /// <summary>
    /// Valores canónicos del origen de un movimiento de stock (<see cref="StockMovement.Origin"/>),
    /// persistido como string en StockMovements.Origin (nvarchar(50), sin CHECK constraint).
    /// Los 3 valores están en uso real. Nota: los ajustes manuales de producto quedan con el
    /// default "MANUAL" (GuardarProducto no setea Origin — ver backlog).
    /// </summary>
    public static class StockOrigin
    {
        public const string Manual         = "MANUAL";
        public const string CargaInicial   = "CARGA_INICIAL";
        public const string Venta          = "VENTA";
        public const string ConsumoInterno = "CONSUMO_INTERNO";
    }
}
