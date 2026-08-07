﻿﻿﻿﻿﻿﻿﻿using CapaDeDatos;
using CapaDeDatos.Repositories;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

// Alias para evitar ambigüedad
using CashRegisterSession = CapaEntidad.Entities.CashRegisterSession;
using PaymentMethodEnum = CapaEntidad.Enums.PaymentMethod;

namespace CapaDeNegocio
{
    public class VentaService
    {
        private readonly VentaRepository _ventaRepo;
        private readonly CashRegisterService _cajaService;
        private readonly ReservaRepository _reservaRepo;
        private readonly ReservationService _reservationService;
        private readonly IAuditService _auditService;
        private readonly StockMovementService _stockService;
        private readonly TicketService _ticketService;
        private readonly IClienteRepository _clienteRepo;
        public VentaService(VentaRepository ventaRepo, CashRegisterService cajaService, ReservaRepository reservaRepo, ReservationService reservationService, IAuditService auditService, StockMovementService stockService, TicketService ticketService, IClienteRepository clienteRepo)
        {
            _ventaRepo = ventaRepo;
            _cajaService = cajaService;
            _reservaRepo = reservaRepo;
            _reservationService = reservationService;
            _auditService = auditService;
            _stockService = stockService;
            _ticketService = ticketService;
            _clienteRepo = clienteRepo;
        }

        // CORRECCIÓN: Usamos el repositorio, no _context
        public Sale ObtenerVentaPorId(int id)
        {
            // Llamamos al método que creamos en el PASO 2
            return _ventaRepo.ObtenerVentaConDetalles(id);
        }

        public List<ItemVentaDTO> BuscarProductosYServicios(string texto)
        {
            return _ventaRepo.BuscarItems(texto);
        }

        public async Task ProcesarVentaAsync(Sale venta, List<SaleDetail> detalles, List<SalePayment> listaPagos, List<int> reservasOrigenIds, bool esAdmin = false, int? currentUserId = null, string? currentUserName = null)
        {
            decimal totalPagado = listaPagos.Sum(p => p.Amount);
            int idUsuario = venta.UserId.GetValueOrDefault();
            string nombreUsuario = currentUserName ?? "Usuario" + idUsuario;

            // Validación de Caja
            if (listaPagos.Any(p => string.Equals(p.PaymentMethod?.Trim(), "EFECTIVO", StringComparison.OrdinalIgnoreCase)))
            {
                // Primero buscar caja del usuario actual
                var session = await _cajaService.GetOpenSessionAsync(idUsuario);
                
                // Si no tiene caja abierta, buscar cualquier caja abierta globalmente
                if (session == null)
                {
                    session = await _cajaService.GetAnyOpenSessionAsync();
                }
                
                if (session == null)
                {
                    throw new InvalidOperationException("No hay una caja abierta para registrar ventas en efectivo.");
                }
            }

            Sale? ventaFinal = null;
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                // 0a. VALIDAR ESTADO ACTIVO DE CLIENTE
                if (venta.ClientId.HasValue)
                {
                    bool clienteActivo = _ventaRepo.ClienteEstaActivo(venta.ClientId.Value);
                    if (!clienteActivo)
                        throw new InvalidOperationException(
                            "El cliente seleccionado está INACTIVO y no puede realizar compras.\n" +
                            "Active el cliente desde el módulo de Clientes para poder registrar ventas a su nombre.");
                }

                // 0b. VALIDACIÓN TRANSACCIONAL DE STOCK Y ESTADO ACTIVO DE PRODUCTOS
                foreach (var det in detalles.Where(d => d.ProductId.HasValue))
                {
                    var productoActual = _stockService.ObtenerProductoActual(det.ProductId.Value);
                    if (productoActual == null)
                        throw new InvalidOperationException($"Producto ID {det.ProductId.Value} no encontrado.");

                    if (!productoActual.IsActive)
                        throw new InvalidOperationException(
                            $"El producto '{det.ItemName}' está INACTIVO y no puede venderse.\n" +
                            "Active el producto desde el módulo de Inventario para poder incluirlo en ventas.");

                    if (!esAdmin && det.Quantity > productoActual.StockQuantity)
                        throw new InvalidOperationException($"Stock insuficiente para '{det.ItemName}'. Disponible: {productoActual.StockQuantity}, Solicitado: {det.Quantity}. El producto fue vendido recientemente.");
                }

                // 0c. VALIDAR ESTADO ACTIVO DE SERVICIOS
                foreach (var det in detalles.Where(d => d.ServiceId.HasValue && d.ServiceId.Value > 0))
                {
                    bool servicioActivo = _ventaRepo.ServicioEstaActivo(det.ServiceId!.Value);
                    if (!servicioActivo)
                        throw new InvalidOperationException(
                            $"El servicio '{det.ItemName}' está INACTIVO y no puede facturarse.\n" +
                            "Active el servicio desde el módulo de Servicios para poder incluirlo en ventas.");
                }

                // 1. Configurar Cabecera Venta
                venta.NumeroVenta = DateTime.Now.ToString("yyyyMMddHHmmss");
                venta.AmountPaid = totalPagado;
                venta.Status = SaleStatus.Pendiente; // Se calculará correctamente después de procesar pagos

                // 2. Guardar Venta
                int ventaId = _ventaRepo.CrearVenta(venta, detalles);
                venta.SaleId = ventaId;

                foreach (var det in detalles.Where(d => d.ProductId.HasValue))
                {
                    var (stockMov, producto) = _stockService.DescontarStock(det.ProductId!.Value, det.Quantity, ventaId, idUsuario, esAdmin, esConsumoInterno: venta.IsInternalSale);

                    if (stockMov.StockAfter <= producto.MinStock)
                    {
                        _auditService.RegistrarLog(
                            idUsuario,
                            nombreUsuario,
                            "Ventas",
                            "STOCK_BAJO",
                            $"Producto '{producto.Name}' con bajo stock. Actual: {stockMov.StockAfter}, Mínimo: {producto.MinStock}");
                    }
                }

                // Auditoría de la venta
                string detalleVenta = $"Venta #{venta.NumeroVenta} procesada. Total: ${venta.TotalAmount:N2}, Pagado: ${totalPagado:N2}, Estado: {venta.Status}";
                _auditService.RegistrarLog(idUsuario, nombreUsuario, "Ventas", "PROCESAR VENTA", detalleVenta);

                foreach (var pago in listaPagos)
                {
                    pago.SaleId = ventaId;
                    pago.PaymentDate = DateTime.Now;
                    pago.UserId = idUsuario;

                    System.Diagnostics.Debug.WriteLine($"[VentaService] Registering payment: SaleId={ventaId}, Method={pago.PaymentMethod}, Amount={pago.Amount}");

                    _ventaRepo.RegistrarPago(pago);

                    if (venta.ClientId.HasValue)
                    {
                        var movimientoBalance = new ClientBalanceMovement
                        {
                            ClientId = venta.ClientId.Value,
                            MovementDate = DateTime.Now,
                            Amount = pago.Amount,
                            MovementType = LedgerMovementType.Payment,
                            ReferenceId = ventaId,
                            ReferenceType = LedgerReferenceType.Sale,
                            Observations = $"Pago venta #{venta.NumeroVenta} - {pago.PaymentMethod}",
                            CreatedBy = idUsuario,
                            CreatedAt = DateTime.Now
                        };
                        _clienteRepo.GuardarMovimientoBalance(movimientoBalance);
                    }

                    if (string.Equals(pago.PaymentMethod?.Trim(), "EFECTIVO", StringComparison.OrdinalIgnoreCase))
                    {
                      await _cajaService.RegisterIncomeAsync(
                        idUsuario,
                        pago.Amount,
                        $"Venta #{venta.NumeroVenta}",
                        CashReferenceType.Venta,
                        PaymentMethodEnum.Efectivo,
                        ventaId,
                        pago.PaymentId
);
                    }
                }

                // Procesar Pagos de Deudas (auto-abono cuando el carrito envía SaleDetail con OriginalSaleId)
                foreach (var det in detalles)
                {
                    if (det.OriginalSaleId.HasValue)
                    {
                        var ventaAntigua = _ventaRepo.GetById(det.OriginalSaleId.Value);
                        if (ventaAntigua != null)
                        {
                            var pagoDeuda = new SalePayment
                            {
                                SaleId = ventaAntigua.SaleId,
                                Amount = det.SubTotal,
                                PaymentDate = DateTime.Now,
                                UserId = idUsuario,
                                PaymentMethod = SalePaymentMethod.ReasignacionDeuda,
                                Notes = $"Pago deuda mediante venta #{venta.NumeroVenta} (Carrito)"
                            };
                            _ventaRepo.RegistrarPago(pagoDeuda);

                            ventaAntigua.AmountPaid = (ventaAntigua.AmountPaid ?? 0m) + det.SubTotal;
                            if (ventaAntigua.AmountPaid >= ventaAntigua.TotalAmount) ventaAntigua.Status = SaleStatus.Pagado;
                            _ventaRepo.ActualizarEstadoVenta(ventaAntigua);

                            // Auditoría del auto-abono para rastreabilidad contable
                            string refVieja = ventaAntigua.NumeroVenta ?? $"#{ventaAntigua.SaleId}";
                            string refNueva = venta.NumeroVenta ?? $"#{venta.SaleId}";
                            _auditService.RegistrarLog(
                                idUsuario, nombreUsuario, "Ventas", "AUTO ABONO",
                                $"Auto-abono aplicado a Venta {refVieja} por ${det.SubTotal:N2} al cobrar Venta {refNueva}");
                        }
                    }
                }
                // 5. Cerrar Reservas — delegamos al servicio para mantener un único punto
                // que decide el estado final ("Completado"), audita y dispara OnReservasChanged.
                if (reservasOrigenIds != null)
                {
                    foreach (var resId in reservasOrigenIds.Distinct())
                    {
                        try
                        {
                            _reservationService.CompletarReserva(resId, idUsuario, nombreUsuario, ventaId);
                        }
                        catch (Exception ex)
                        {
                            string detalleError = $"Error actualizando reserva ID {resId} en venta #{venta.NumeroVenta}: {ex.Message}";
                            _auditService.RegistrarLog(idUsuario, nombreUsuario, "Reservas", "ERROR", detalleError);
                        }
                    }
                }

                // 7. ACTUALIZAR ESTADO FINAL
                ventaFinal = _ventaRepo.ObtenerVentaConDetalles(ventaId);
                decimal totalPagadoFinal = ventaFinal.Payments.Sum(p => p.Amount);
                ventaFinal.AmountPaid = totalPagadoFinal;
                bool quedaPagada = totalPagadoFinal >= ventaFinal.TotalAmount - 0.01m;
                ventaFinal.Status = quedaPagada ? SaleStatus.Pagado : SaleStatus.Pendiente;
                _ventaRepo.ActualizarEstadoVenta(ventaFinal);

                if (quedaPagada && venta.ClientId.HasValue)
                {
                    var movimientoSaldado = new ClientBalanceMovement
                    {
                        ClientId = venta.ClientId.Value,
                        MovementDate = DateTime.Now,
                        Amount = -totalPagadoFinal,
                        MovementType = LedgerMovementType.Adjustment,
                        ReferenceId = ventaId,
                        ReferenceType = LedgerReferenceType.Sale,
                        Observations = $"Saldado completamente - Venta #{venta.NumeroVenta}",
                        CreatedBy = idUsuario,
                        CreatedAt = DateTime.Now
                    };
                    _clienteRepo.GuardarMovimientoBalance(movimientoSaldado);
                }

                scope.Complete();
            }

            // Ticket FUERA del scope — su fallo no revierte la venta
            try
            {
                string ticketPath = _ticketService.GenerarTicketPDF(ventaFinal!);
                ventaFinal!.TicketPath = ticketPath;
                _ventaRepo.ActualizarEstadoVenta(ventaFinal);
            }
            catch (Exception ex)
            {
                _auditService.RegistrarLog(idUsuario, currentUserName ?? "Sistema", "Tickets", "ERROR",
                    $"Error generando ticket para Venta #{venta.NumeroVenta}: {ex.Message}");
            }
        }

        public async Task AnularVentaAsync(int saleId, int userId, string username)
        {
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var venta = _ventaRepo.GetById(saleId);
                if (venta == null) throw new Exception("Venta no encontrada.");
                if (venta.Status == SaleStatus.Anulada) throw new Exception("La venta ya está anulada.");

                // REGLA CRÍTICA: Solo se puede anular ventas de la sesión de caja actual
                var sesionCajaActual = await _cajaService.GetAnyOpenSessionAsync();
                if (sesionCajaActual == null)
                {
                    throw new InvalidOperationException("No hay ninguna sesión de caja abierta. No se pueden anular ventas de sesiones cerradas.");
                }

                // Verificar si la venta pertenece a la sesión actual
                var ventaEnSesionActual = _ventaRepo.VentaPerteneceASesionCaja(saleId, sesionCajaActual.SessionId);
                if (!ventaEnSesionActual)
                {
                    throw new InvalidOperationException($"No se puede anular la venta #{venta.NumeroVenta} porque pertenece a una sesión de caja ya cerrada. Solo se pueden anular ventas de la sesión actual (ID: {sesionCajaActual.SessionId}).");
                }

                // 1. Cambiar estado
                venta.Status = SaleStatus.Anulada;
                _ventaRepo.ActualizarEstadoVenta(venta);

                // 2. Revertir Stock (Devolución)
                foreach (var det in venta.SaleDetails)
                {
                    if (det.ProductId.HasValue)
                    {
                        _stockService.RegistrarMovimiento(new StockMovement
                        {
                            ProductId = det.ProductId.Value,
                            UserId = userId,
                            QuantityChange = det.Quantity, // Sumar al stock
                            MovementDate = DateTime.Now,
                            Reason = $"Anulación Venta #{venta.NumeroVenta}"
                        });
                    }
                }

                // 3. Revertir Caja (Si hubo pagos en efectivo)
                var pagosEfectivo = venta.Payments.Where(p => p.PaymentMethod?.ToUpper() == "EFECTIVO").Sum(p => p.Amount);
                if (pagosEfectivo > 0)
                {
                    // Registramos un EGRESO para anular el ingreso
                    await _cajaService.RegisterExpenseAsync(userId, pagosEfectivo, $"Anulación Venta #{venta.NumeroVenta}", CashReferenceType.Anulacion, PaymentMethodEnum.Efectivo);
                }

                // 4. Revertir el ledger del cliente (ClientBalanceMovements).
                // Negamos cada movimiento existente de la venta (pagos + ajuste de saldado) para
                // que el neto del ledger para esta venta vuelva a 0. Sin esto quedaban pagos fantasma.
                if (venta.ClientId.HasValue)
                {
                    foreach (var mov in _clienteRepo.ObtenerMovimientosPorVenta(saleId))
                    {
                        _clienteRepo.GuardarMovimientoBalance(new ClientBalanceMovement
                        {
                            ClientId = mov.ClientId,
                            MovementDate = DateTime.Now,
                            Amount = -mov.Amount,
                            MovementType = LedgerMovementType.Adjustment,
                            ReferenceId = saleId,
                            ReferenceType = LedgerReferenceType.SaleCancellation,
                            Observations = $"Reverso por anulación venta #{venta.NumeroVenta} (mov #{mov.MovementId})",
                            CreatedBy = userId,
                            CreatedAt = DateTime.Now
                        });
                    }
                }

                // 5. Auditoría
                _auditService.RegistrarLog(userId, username, "Ventas", "ANULAR", $"Se anuló la venta #{venta.NumeroVenta}");

                scope.Complete();
            }
        }

        public List<Sale> FiltrarVentas(DateTime desde, DateTime hasta, string busqueda)
        {
            return _ventaRepo.ObtenerVentasPorFiltro(desde, hasta, busqueda);
        }

        public List<Sale> ObtenerPorCliente(int clientId)
            => _ventaRepo.ObtenerPorCliente(clientId);

        public void ActualizarRutaTicket(int saleId, string path)
        {
            var venta = _ventaRepo.GetById(saleId);
            if (venta != null)
            {
                venta.TicketPath = path;
                _ventaRepo.ActualizarEstadoVenta(venta);
            }
        }
    } 
}
