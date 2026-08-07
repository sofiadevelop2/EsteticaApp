using CapaDeDatos.Repositories;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

// Alias para resolver conflicto
using PaymentMethodEnum = CapaEntidad.Enums.PaymentMethod;

namespace CapaDeNegocio.Services
{
    /// <summary>
    /// Servicio de gestión de caja - Implementa lógica de negocio con principios DDD
    /// CashRegisterSession es el Aggregate Root que controla el ciclo de vida
    /// </summary>
    public class CashRegisterService
    {
        private readonly CashRegisterSessionRepository _sessionRepository;
        private readonly CashMovementRepository _movementRepository;
        private readonly ILogger<CashRegisterService> _logger;

        public CashRegisterService(
            CashRegisterSessionRepository sessionRepository,
            CashMovementRepository movementRepository,
            ILogger<CashRegisterService> logger)
        {
            _sessionRepository = sessionRepository;
            _movementRepository = movementRepository;
            _logger = logger;
        }

        #region Gestión de Sesiones

        /// <summary>
        /// Abre una nueva sesión de caja
        /// </summary>
        public async Task<CashRegisterSession> OpenCashRegisterAsync(int userId, decimal initialBalance, decimal reportedBalance, int createdBy)
        {
            // Validar que no tenga caja abierta
            if (await _sessionRepository.HasOpenSessionAsync(userId))
            {
                throw new InvalidOperationException("El usuario ya tiene una caja abierta.");
            }

            // Crear nueva sesión
            var session = new CashRegisterSession
            {
                UserId = userId,
                InitialBalance = initialBalance,
                OpeningBalanceReported = reportedBalance,
                CreatedBy = createdBy,
                Status = CashRegisterStatus.Abierta,
                OpenDate = DateTime.Now
            };

            // Sesión + movimiento de apertura deben persistirse atómicamente:
            // si el movimiento falla, no puede quedar una caja abierta sin apertura.
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                // Guardar sesión
                session = await _sessionRepository.CreateAsync(session);

                // Crear movimiento de apertura
                var openingMovement = CashMovement.CreateOpeningMovement(
                    session.SessionId,
                    userId,
                    initialBalance,
                    createdBy
                );
                await _movementRepository.CreateAsync(openingMovement);

                scope.Complete();
            }

            _logger.LogInformation($"Caja abierta - Usuario: {userId}, Sesión: {session.SessionId}, Monto: {initialBalance:C2}");

            return session;
        }

        /// <summary>
        /// Cierra una sesión de caja
        /// </summary>
        public async Task<CashRegisterSession> CloseCashRegisterAsync(int sessionId, decimal reportedBalance, int closedByUserId, string? notes = null)
        {
            var session = await _sessionRepository.GetByIdAsync(sessionId);
            if (session == null)
            {
                throw new ArgumentException("Sesión de caja no encontrada.");
            }

            if (session.Status != CashRegisterStatus.Abierta)
            {
                throw new InvalidOperationException("La caja ya está cerrada.");
            }

            // Calcular balance del sistema
            var systemBalance = await _movementRepository.GetCurrentBalanceAsync(sessionId);
            var difference = reportedBalance - systemBalance;

            // Cierre de sesión + movimiento de cierre deben persistirse atómicamente:
            // si el movimiento falla, no puede quedar una sesión cerrada sin su cierre.
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                // Cerrar sesión
                var success = await _sessionRepository.CloseSessionAsync(sessionId, reportedBalance, systemBalance, closedByUserId, notes ?? string.Empty);
                if (!success)
                {
                    throw new InvalidOperationException("No se pudo cerrar la sesión de caja.");
                }

                // Crear movimiento de cierre
                var closingMovement = CashMovement.CreateClosingMovement(
                    sessionId,
                    session.UserId,
                    systemBalance,
                    reportedBalance,
                    difference,
                    closedByUserId
                );
                await _movementRepository.CreateAsync(closingMovement);

                scope.Complete();
            }

            _logger.LogInformation($"Caja cerrada - Sesión: {sessionId}, Sistema: {systemBalance:C2}, Reportado: {reportedBalance:C2}, Diferencia: {difference:C2}");

            // Obtener sesión actualizada
            return await _sessionRepository.GetByIdAsync(sessionId);
        }

        /// <summary>
        /// Obtiene la sesión activa de un usuario
        /// </summary>
        public async Task<CashRegisterSession> GetOpenSessionAsync(int userId)
        {
            return await _sessionRepository.GetOpenSessionByUserAsync(userId);
        }

        /// <summary>
        /// Obtiene cualquier caja abierta (global, no por usuario específico)
        /// </summary>
        public async Task<CashRegisterSession?> GetAnyOpenSessionAsync()
        {
            return await _sessionRepository.GetAnyOpenSessionAsync();
        }

        #endregion

        #region Gestión de Movimientos

        /// <summary>
        /// Registra un movimiento de ingreso
        /// </summary>
        public async Task<CashMovement> RegisterIncomeAsync(int userId, decimal amount, string description, 
            string referenceType, PaymentMethodEnum paymentMethod, int? referenceId = null, int? paymentId = null)
        {
            // Buscar primero la caja del usuario actual
            var session = await _sessionRepository.GetOpenSessionByUserAsync(userId);
            
            // Si no tiene, buscar cualquier caja abierta en el sistema
            if (session == null)
            {
                session = await _sessionRepository.GetAnyOpenSessionAsync();
            }

            if (session == null)
            {
                throw new InvalidOperationException("No hay una caja abierta para registrar ingresos.");
            }

            session.ValidateCanAddMovement();

            var movement = CashMovement.CreateIncomeMovement(
                session.SessionId,
                userId,
                amount,
                description,
                referenceType,
                paymentMethod,
                referenceId,
                paymentId
            );

            var result = await _movementRepository.CreateAsync(movement);
            
            _logger.LogInformation($"Ingreso registrado - Usuario: {userId}, Monto: {amount:C2}, Descripción: {description}");

            // Notificar que se realizó un movimiento
            OnMovimientoCajaRealizado?.Invoke();

            return result;
        }

        /// <summary>
        /// Registra un movimiento de egreso
        /// </summary>
        public async Task<CashMovement> RegisterExpenseAsync(int userId, decimal amount, string description, 
            string referenceType, PaymentMethodEnum paymentMethod, int? referenceId = null)
        {
            // Buscar primero la caja del usuario actual
            var session = await _sessionRepository.GetOpenSessionByUserAsync(userId);

            // Si no tiene, buscar cualquier caja abierta en el sistema
            if (session == null)
            {
                session = await _sessionRepository.GetAnyOpenSessionAsync();
            }

            if (session == null)
            {
                throw new InvalidOperationException("No hay una caja abierta para registrar egresos.");
            }

            session.ValidateCanAddMovement();

            var movement = CashMovement.CreateExpenseMovement(
                session.SessionId,
                userId,
                amount,
                description,
                referenceType,
                paymentMethod,
                referenceId
            );

            var result = await _movementRepository.CreateAsync(movement);
            
            _logger.LogInformation($"Egreso registrado - Usuario: {userId}, Monto: {amount:C2}, Descripción: {description}");

            // Notificar que se realizó un movimiento
            OnMovimientoCajaRealizado?.Invoke();

            return result;
        }

        /// <summary>
        /// Registra un movimiento de ajuste
        /// </summary>
        // Capacidad implementada, sin UI expuesta aún (no borrar en barridos de código muerto).
        public async Task<CashMovement> RegisterAdjustmentAsync(int userId, decimal amount, string description, int createdBy)
        {
            var session = await _sessionRepository.GetOpenSessionByUserAsync(userId)
                       ?? await _sessionRepository.GetAnyOpenSessionAsync();
            if (session == null)
            {
                throw new InvalidOperationException("No hay ninguna caja abierta en el sistema.");
            }

            session.ValidateCanAddMovement();

            var movement = CashMovement.CreateAdjustmentMovement(
                session.SessionId,
                userId,
                amount,
                description,
                createdBy
            );

            var result = await _movementRepository.CreateAsync(movement);
            
            _logger.LogInformation($"Ajuste registrado - Usuario: {userId}, Monto: {amount:C2}, Descripción: {description}");

            // Notificar que se realizó un movimiento
            OnMovimientoCajaRealizado?.Invoke();

            return result;
        }

        /// <summary>
        /// Anula un movimiento existente
        /// </summary>
        // Capacidad implementada, sin UI expuesta aún (no borrar en barridos de código muerto).
        public async Task<bool> CancelMovementAsync(int movementId, int cancelledByUserId, string reason)
        {
            var movement = await _movementRepository.GetByIdAsync(movementId);
            if (movement == null)
            {
                throw new ArgumentException("Movimiento no encontrado.");
            }

            // Verificar que la sesión esté abierta
            var session = await _sessionRepository.GetByIdAsync(movement.SessionId);
            if (session == null || session.Status != CashRegisterStatus.Abierta)
            {
                throw new InvalidOperationException("Solo se pueden anular movimientos de cajas abiertas.");
            }

            var success = await _movementRepository.CancelAsync(movementId, cancelledByUserId, reason);
            
            if (success)
            {
                _logger.LogInformation($"Movimiento anulado - ID: {movementId}, Razón: {reason}");
                
                // Notificar que se realizó un movimiento
                OnMovimientoCajaRealizado?.Invoke();
            }

            return success;
        }

        /// <summary>
        /// Obtiene movimientos por sesión
        /// </summary>
        public async Task<IEnumerable<CashMovement>> GetMovementsBySessionAsync(int sessionId)
        {
            return await _movementRepository.GetBySessionAsync(sessionId);
        }

        /// <summary>
        /// Obtiene el saldo actual de una sesión específica de caja.
        /// </summary>
        public async Task<decimal> GetBalanceBySessionAsync(int sessionId)
        {
            return await _movementRepository.GetCurrentBalanceAsync(sessionId);
        }

        /// <summary>
        /// Obtiene sesiones por rango de fechas
        /// </summary>
        public async Task<IEnumerable<CashRegisterSession>> GetSessionsByDateRangeAsync(DateTime startDate, DateTime endDate, int? userId = null)
        {
            return await _sessionRepository.GetSessionsByDateRangeAsync(startDate, endDate, userId);
        }

        #endregion

        #region Consultas y Reportes

        /// <summary>
        /// Busca movimientos por texto
        /// </summary>
        // Capacidad implementada, sin UI expuesta aún (no borrar en barridos de código muerto).
        public async Task<IEnumerable<CashMovement>> SearchMovementsAsync(string searchText, DateTime? startDate = null, DateTime? endDate = null)
        {
            return await _movementRepository.SearchByDescriptionAsync(searchText, startDate, endDate);
        }

        /// <summary>
        /// Obtiene reporte de cajas por período
        /// </summary>
        // Capacidad implementada, sin UI expuesta aún (no borrar en barridos de código muerto).
        public async Task<object> GetCashRegisterReportAsync(DateTime startDate, DateTime endDate)
        {
            return await _sessionRepository.GetSummaryByPeriodAsync(startDate, endDate);
        }

        #endregion

        #region Eventos

        /// <summary>
        /// Evento que se dispara cuando se realiza un movimiento de caja
        /// </summary>
        public event Action? OnMovimientoCajaRealizado;

        #endregion
    }
}
