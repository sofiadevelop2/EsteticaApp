namespace CapaEntidad
{
    /// <summary>
    /// Valores canónicos del estado de una reserva (<see cref="Reservation.Status"/>),
    /// persistidos como string en Reservations.Status (nvarchar(20)) y validados por el
    /// CHECK constraint CK_Reservations_Status. Única fuente de verdad del string exacto:
    /// centralizar acá evita divergencias como el bug "Cancelada"/"Anulada" vs "Cancelado".
    /// Los valores DEBEN coincidir exactamente con los del CHECK (case-sensitive en la BD).
    /// </summary>
    public static class ReservationStatus
    {
        public const string Pendiente  = "Pendiente";
        public const string Confirmado = "Confirmado";
        public const string EnCurso    = "En Curso";
        public const string Completado = "Completado";
        public const string Cancelado  = "Cancelado";
    }
}
