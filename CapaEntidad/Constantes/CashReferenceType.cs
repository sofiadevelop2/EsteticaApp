namespace CapaEntidad
{
    /// <summary>
    /// Valores canónicos del tipo de referencia de un movimiento de caja
    /// (<see cref="Entities.CashMovement.ReferenceType"/>), persistido como string en
    /// CashMovements.ReferenceType (nvarchar(200), sin CHECK constraint), en TitleCase.
    /// Se llama CashReferenceType para diferenciarlo del ReferenceType del ledger
    /// (<see cref="LedgerReferenceType"/>, valores MAYÚS "SALE"/…).
    /// Nota: "Ingreso"/"Egreso" son redundantes con CashMovement.Type (enum) — ver backlog.
    /// </summary>
    public static class CashReferenceType
    {
        public const string Sistema   = "Sistema";
        public const string Venta     = "Venta";
        public const string Abono     = "Abono";
        public const string Anulacion = "Anulación";
        public const string Ingreso   = "Ingreso";
        public const string Egreso    = "Egreso";
    }
}
