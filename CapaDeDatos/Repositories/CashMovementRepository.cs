using CapaEntidad.Entities;
using CapaEntidad.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Alias para evitar ambigüedad
using CashMovement = CapaEntidad.Entities.CashMovement;
using CashRegisterSession = CapaEntidad.Entities.CashRegisterSession;

namespace CapaDeDatos.Repositories
{
    /// <summary>
    /// Repositorio para gestión de movimientos de caja
    /// Implementa operaciones CRUD y consultas especializadas
    /// </summary>
    public class CashMovementRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public CashMovementRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        /// <summary>
        /// Obtiene un movimiento por su ID
        /// </summary>
        public async Task<CashMovement?> GetByIdAsync(int movementId)
        {
            using var ctx = _factory.CreateDbContext();
            return await ctx.CashMovements
                .Include(m => m.Session)
                .Include(m => m.User)
                .Include(m => m.CreatedByUser)
                .Include(m => m.CancelledByUser)
                .FirstOrDefaultAsync(m => m.MovementId == movementId);
        }

        /// <summary>
        /// Obtiene todos los movimientos de una sesión
        /// </summary>
        public async Task<IEnumerable<CashMovement>> GetBySessionAsync(int sessionId)
        {
            using var ctx = _factory.CreateDbContext();
            return await ctx.CashMovements
                .Include(m => m.User)
                .Include(m => m.CreatedByUser)
                .Where(m => m.SessionId == sessionId)
                .OrderBy(m => m.Date)
                .ToListAsync();
        }

        /// <summary>
        /// Crea un nuevo movimiento
        /// </summary>
        public async Task<CashMovement> CreateAsync(CashMovement movement)
        {
            movement.Validate();
            using var ctx = _factory.CreateDbContext();
            ctx.CashMovements.Add(movement);
            await ctx.SaveChangesAsync();
            return movement;
        }

        /// <summary>
        /// Actualiza un movimiento existente
        /// </summary>
        public async Task UpdateAsync(CashMovement movement)
        {
            using var ctx = _factory.CreateDbContext();
            // Buscar el movimiento existente para evitar problemas de tracking
            var existingMovement = await ctx.CashMovements.FindAsync(movement.MovementId);
            if (existingMovement == null)
                throw new InvalidOperationException($"Movimiento con ID {movement.MovementId} no encontrado");

            existingMovement.SessionId = movement.SessionId;
            existingMovement.UserId = movement.UserId;
            existingMovement.Type = movement.Type;
            existingMovement.ReferenceType = movement.ReferenceType;
            existingMovement.ReferenceId = movement.ReferenceId;
            existingMovement.Amount = movement.Amount;
            existingMovement.Description = movement.Description;
            existingMovement.Date = movement.Date;
            existingMovement.PaymentMethod = movement.PaymentMethod;
            existingMovement.PaymentId = movement.PaymentId;
            existingMovement.CreatedBy = movement.CreatedBy;
            existingMovement.IsCancelled = movement.IsCancelled;
            existingMovement.CancelledAt = movement.CancelledAt;
            existingMovement.CancelledBy = movement.CancelledBy;
            existingMovement.CancellationReason = movement.CancellationReason;

            await ctx.SaveChangesAsync();
        }

        /// <summary>
        /// Anula un movimiento
        /// </summary>
        public async Task<bool> CancelAsync(int movementId, int cancelledByUserId, string reason)
        {
            var movement = await GetByIdAsync(movementId);
            if (movement == null || movement.IsCancelled || movement.Session == null)
                return false;

            movement.Cancel(cancelledByUserId, reason);
            await UpdateAsync(movement);
            return true;
        }

        /// <summary>
        /// Busca movimientos por descripción
        /// </summary>
        public async Task<IEnumerable<CashMovement>> SearchByDescriptionAsync(string searchText, DateTime? startDate = null, DateTime? endDate = null)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.CashMovements
                .Include(m => m.Session)
                .Include(m => m.User)
                .Where(m => EF.Functions.Like(m.Description, $"%{searchText}%") && !m.IsCancelled);

            if (startDate.HasValue)
                query = query.Where(m => m.Date >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(m => m.Date <= endDate.Value);

            return await query
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene balance actual de una sesión
        /// </summary>
        public async Task<decimal> GetCurrentBalanceAsync(int sessionId)
        {
            using var ctx = _factory.CreateDbContext();
            var movements = await ctx.CashMovements
                .Where(m => m.SessionId == sessionId && !m.IsCancelled)
                .ToListAsync();

            decimal balance = 0;
            foreach (var movement in movements)
            {
                switch (movement.Type)
                {
                    case MovementType.Apertura:
                    case MovementType.Ingreso:
                        balance += movement.Amount;
                        break;
                    case MovementType.Egreso:
                        balance -= movement.Amount;
                        break;
                    case MovementType.Ajuste:
                        balance += movement.Amount; // El signo está incluido en el amount
                        break;
                }
            }

            return balance;
        }

    }
}
