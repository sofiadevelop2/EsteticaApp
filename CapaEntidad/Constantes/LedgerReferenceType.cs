namespace CapaEntidad
{
    /// <summary>
    /// Valores canónicos del tipo de referencia del ledger de cliente
    /// (<see cref="Entities.ClientBalanceMovement.ReferenceType"/>), persistido como string en
    /// ClientBalanceMovements.ReferenceType (nvarchar(50), sin CHECK constraint).
    /// Se llama LedgerReferenceType (no ReferenceType) para diferenciarlo del ReferenceType de caja
    /// (CashMovement.ReferenceType, valores TitleCase "Venta"/"Abono"/…, otra familia).
    /// "RESERVATION"/"MANUAL" están documentados en la entidad pero hoy no se usan en código.
    /// </summary>
    public static class LedgerReferenceType
    {
        public const string Sale             = "SALE";
        public const string SaleCancellation = "SALE_CANCELLATION";
    }
}
