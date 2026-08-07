using System.ComponentModel;

namespace CapaEntidad.Enums
{
    /// <summary>
    /// Estados de una sesión de caja
    /// </summary>
    public enum CashRegisterStatus
    {
        [Description("Abierta")]
        Abierta = 1,
        
        [Description("Cerrada")]
        Cerrada = 2
    }

    /// <summary>
    /// Tipos de movimiento de caja
    /// </summary>
    public enum MovementType
    {
        [Description("Apertura")]
        Apertura = 1,
        
        [Description("Ingreso")]
        Ingreso = 2,
        
        [Description("Egreso")]
        Egreso = 3,
        
        [Description("Ajuste")]
        Ajuste = 4,
        
        [Description("Cierre")]
        Cierre = 5
    }

    /// <summary>
    /// Métodos de pago para movimientos de caja
    /// </summary>
    public enum PaymentMethod
    {
        [Description("Efectivo")]
        Efectivo = 1,
        
        [Description("Tarjeta de Débito")]
        TarjetaDebito = 2,
        
        [Description("Tarjeta de Crédito")]
        TarjetaCredito = 6,

        [Description("Transferencia")]
        Transferencia = 3,
        
        [Description("Billetera Digital")]
        BilleteraDigital = 4,

        [Description("Otros")]
        Otros = 5
    }
}
