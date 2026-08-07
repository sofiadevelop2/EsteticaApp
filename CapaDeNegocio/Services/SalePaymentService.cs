using CapaDeDatos;
using CapaDeDatos.Repositories;
using CapaEntidad;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks; // Necesario para Async/Await
using System.Transactions;

// Alias para evitar ambigüedad
using CashMovement = CapaEntidad.Entities.CashMovement;

namespace CapaDeNegocio.Services
{
    public class SalePaymentService
    {
        private readonly SalePaymentRepository _paymentRepo;
        private readonly CashRegisterSessionRepository _cajaRepo;
        private readonly CashMovementRepository _movementRepo;
        private readonly VentaRepository _ventaRepo;
        private readonly IClienteRepository _clienteRepo;

        public SalePaymentService(SalePaymentRepository paymentRepo, CashRegisterSessionRepository cajaRepo, CashMovementRepository movementRepo, VentaRepository ventaRepo, IClienteRepository clienteRepo)
        {
            _paymentRepo = paymentRepo;
            _cajaRepo = cajaRepo;
            _movementRepo = movementRepo;
            _ventaRepo = ventaRepo;
            _clienteRepo = clienteRepo;
        }

        // 1. MÉTODO PARA REGISTRAR EL PAGO (Impacta en Pagos y en Caja)
        public async Task RegistrarAbonoAsync(int saleId, decimal monto, string metodoPago, int userId, string notas = "")
        {
            // A) Validaciones básicas
            if (monto <= 0) throw new Exception("El monto debe ser mayor a cero.");
            if (string.IsNullOrEmpty(metodoPago)) throw new Exception("Debe seleccionar un método de pago.");

            // B) Obtener la venta para validar deuda
            var venta = _ventaRepo.ObtenerPorId(saleId);
            if (venta == null) throw new Exception("La venta no existe.");

            decimal pagado = venta.AmountPaid ?? 0;
            decimal deuda = venta.TotalAmount - pagado;

            // Permitimos un margen de error de 0.01 por redondeos decimales
            if (monto > (deuda + 0.01m))
            {
                throw new Exception($"El abono ({monto:C2}) supera la deuda pendiente ({deuda:C2}).");
            }

            // C) Crear el objeto de Pago
            var pago = new SalePayment
            {
                SaleId = saleId,
                Amount = monto,
                PaymentDate = DateTime.Now,
                PaymentMethod = metodoPago, // String para la tabla de Pagos
                UserId = userId,
                Notes = notas
            };

            // C.1) Resolver la caja abierta ANTES de escribir (fail-fast): si es Efectivo y no
            // hay caja, cortamos acá SIN tocar la BD, en vez de escribir pago/ledger/estado y
            // depender del rollback del scope.
            var sesion = await _cajaRepo.GetOpenSessionByUserAsync(userId);

            // Si no tiene caja abierta, buscar cualquier caja abierta globalmente
            if (sesion == null)
            {
                sesion = await _cajaRepo.GetAnyOpenSessionAsync();
            }

            // Fail-fast: si es Efectivo, OBLIGATORIAMENTE debe haber caja abierta. Se valida
            // ANTES del scope para no escribir pago/ledger/estado y tener que revertir.
            if (sesion == null && string.Equals(metodoPago, SalePaymentMethod.Efectivo, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("No tiene una caja abierta para recibir dinero en Efectivo. Por favor, abra la caja primero.");
            }

            // Pago + ledger + estado + movimiento de caja se persisten atómicamente.
            // async (await en el CreateAsync del movimiento) → AsyncFlowOption.Enabled.
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                // D) Guardar el Pago en Base de Datos
                _paymentRepo.RegistrarPago(pago);

                // D.0) Ledger del cliente: registrar el abono como PAYMENT (mismo patrón que
                // ProcesarVentaAsync). ReferenceType="SALE" + ReferenceId=saleId para que la
                // anulación (F3) lo reverse junto con el resto de los movimientos de la venta.
                if (venta.ClientId.HasValue)
                {
                    _clienteRepo.GuardarMovimientoBalance(new ClientBalanceMovement
                    {
                        ClientId = venta.ClientId.Value,
                        MovementDate = DateTime.Now,
                        Amount = monto,
                        MovementType = LedgerMovementType.Payment,
                        ReferenceId = saleId,
                        ReferenceType = LedgerReferenceType.Sale,
                        Observations = $"Abono venta #{venta.NumeroVenta ?? saleId.ToString()} - {SalePaymentMethod.ToDisplay(metodoPago)}",
                        CreatedBy = userId,
                        CreatedAt = DateTime.Now
                    });
                }

                // D.1) Actualizar deuda de la venta (AmountPaid / Status)
                venta.AmountPaid = (venta.AmountPaid ?? 0m) + monto;
                if (venta.AmountPaid >= venta.TotalAmount)
                {
                    venta.Status = SaleStatus.Pagado;
                }
                _ventaRepo.ActualizarEstadoVenta(venta);

                // Si hay sesión (aunque sea tarjeta, es bueno registrarlo), creamos el movimiento
                if (sesion != null)
                {
                    // Intentar convertir el string (ej: "Tarjeta Credito") al Enum (ej: TarjetaCredito)
                    // Si falla, lo marca como "Otros" para no romper el sistema
                    var metodoEnum = SalePaymentMethod.ToEnum(metodoPago);

                    var movimiento = new CashMovement
                    {
                        SessionId = sesion.SessionId,
                        UserId = userId,
                        Date = DateTime.Now,
                        Type = MovementType.Ingreso,
                        ReferenceType = CashReferenceType.Abono,
                        Description = $"Abono Venta #{venta.NumeroVenta ?? saleId.ToString()} - {venta.Client?.FirstName ?? "Cliente"}",
                        Amount = monto,
                        PaymentMethod = metodoEnum, // Aquí usamos el Enum convertido correctamente
                        PaymentId = pago.PaymentId,
                        ReferenceId = saleId
                    };

                    await _movementRepo.CreateAsync(movimiento);
                }

                scope.Complete();
            }
        }
    }
}
