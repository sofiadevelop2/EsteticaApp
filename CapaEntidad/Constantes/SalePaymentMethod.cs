using PaymentMethodEnum = CapaEntidad.Enums.PaymentMethod;

namespace CapaEntidad
{
    /// <summary>
    /// Valores canónicos del método de pago persistido como string en SalePayments.PaymentMethod
    /// (y Sales.PaymentMethod). MAYÚSCULAS con guión bajo, sin tildes, alineado 1:1 al enum de caja
    /// <see cref="Enums.PaymentMethod"/> — así el string y el enum quedan sincronizados y la conversión
    /// no depende de Enum.TryParse con casing suelto.
    /// Se llama SalePaymentMethod (no PaymentMethod) para NO colisionar con el enum.
    /// NO incluye "Ref. Venta #..." (marca de reasignación de deuda, no un método — mini-proyecto aparte).
    /// </summary>
    public static class SalePaymentMethod
    {
        public const string Efectivo       = "EFECTIVO";
        public const string Transferencia  = "TRANSFERENCIA";
        public const string TarjetaDebito  = "TARJETA_DEBITO";
        public const string TarjetaCredito = "TARJETA_CREDITO";

        /// <summary>
        /// NO es un método de pago: marca de reasignación de deuda que el auto-abono del carrito
        /// escribe en SalePayments.PaymentMethod de la venta VIEJA cuando una venta nueva salda su
        /// deuda (VentaService). Vive en esta columna por conveniencia, pero representa plata ya
        /// cobrada en la venta nueva, no un cobro nuevo → los reportes deben EXCLUIRLA para no
        /// contar dos veces. Ver ReportService / parte (c) del refactor de PaymentMethod.
        /// </summary>
        public const string ReasignacionDeuda = "REASIGNACION_DEUDA";

        /// <summary>
        /// Mapa explícito canónico → enum de caja. Reemplaza el Enum.TryParse frágil
        /// (que se rompía con el guión bajo). Normaliza a MAYÚS para tolerar casing viejo
        /// durante la transición; cualquier valor no reconocido cae en Otros.
        /// </summary>
        public static PaymentMethodEnum ToEnum(string? metodo) => (metodo ?? "").ToUpperInvariant() switch
        {
            Efectivo       => PaymentMethodEnum.Efectivo,
            Transferencia  => PaymentMethodEnum.Transferencia,
            TarjetaDebito  => PaymentMethodEnum.TarjetaDebito,
            TarjetaCredito => PaymentMethodEnum.TarjetaCredito,
            _              => PaymentMethodEnum.Otros
        };

        /// <summary>
        /// Mapa canónico → etiqueta de display (para UI/tickets), así no se muestra "TARJETA_CREDITO".
        /// </summary>
        public static string ToDisplay(string? metodo) => (metodo ?? "").ToUpperInvariant() switch
        {
            Efectivo       => "Efectivo",
            Transferencia  => "Transferencia",
            TarjetaDebito  => "Tarjeta de Débito",
            TarjetaCredito => "Tarjeta de Crédito",
            ReasignacionDeuda => "Reasignación de deuda",
            _              => metodo ?? "-"
        };
    }
}
