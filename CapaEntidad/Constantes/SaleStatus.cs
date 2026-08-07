namespace CapaEntidad
{
    /// <summary>
    /// Valores canónicos del estado de una venta (<see cref="Sale.Status"/>), persistidos como
    /// string en Sales.Status (nvarchar(20), en MAYÚSCULAS). Única fuente de verdad del string
    /// exacto: centralizar acá evita divergencias de casing (ej. "Pagado" vs "PAGADO").
    /// Nota: Sales.Status NO tiene CHECK constraint — la consistencia la garantiza el código,
    /// razón de más para usar estas constantes en todo write/read.
    /// </summary>
    public static class SaleStatus
    {
        public const string Pendiente = "PENDIENTE";
        public const string Pagado    = "PAGADO";
        public const string Anulada   = "ANULADA";
    }
}
