namespace CapaEntidad
{
    /// <summary>
    /// Valores canónicos del tipo de movimiento del ledger de cliente
    /// (<see cref="Entities.ClientBalanceMovement.MovementType"/>), persistido como string en
    /// ClientBalanceMovements.MovementType (nvarchar(50), sin CHECK constraint).
    /// Se llama LedgerMovementType (no MovementType) para NO colisionar con el enum
    /// <see cref="Enums.MovementType"/> de caja. "CHARGE" está documentado en la entidad pero
    /// hoy no se usa en código; si aparece un uso real, agregar la constante entonces.
    /// </summary>
    public static class LedgerMovementType
    {
        public const string Payment    = "PAYMENT";
        public const string Adjustment = "ADJUSTMENT";
    }
}
