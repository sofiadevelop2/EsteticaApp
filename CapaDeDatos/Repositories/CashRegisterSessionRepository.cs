using CapaEntidad.Entities;
using CapaEntidad.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Alias para evitar ambigüedad
using CashRegisterSession = CapaEntidad.Entities.CashRegisterSession;
using CashMovement = CapaEntidad.Entities.CashMovement;

namespace CapaDeDatos.Repositories
{
    /// <summary>
    /// Repositorio para gestión de sesiones de caja
    /// Implementa operaciones CRUD y consultas especializadas
    /// </summary>
    public class CashRegisterSessionRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public CashRegisterSessionRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        /// <summary>
        /// Obtiene una sesión por su ID
        /// </summary>
        public async Task<CashRegisterSession?> GetByIdAsync(int sessionId)
        {
            using var ctx = _factory.CreateDbContext();
            return await ctx.CashRegisterSessions
                .Include(s => s.User)
                .Include(s => s.CreatedByUser)
                .Include(s => s.ClosedByUser)
                .Include(s => s.Movements)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);
        }

        /// <summary>
        /// Obtiene la sesión activa de un usuario
        /// </summary>
        public async Task<CashRegisterSession?> GetOpenSessionByUserAsync(int userId)
        {
            using var ctx = _factory.CreateDbContext();
            return await ctx.CashRegisterSessions
                .Include(s => s.User)
                .Include(s => s.Movements)
                .FirstOrDefaultAsync(s => s.UserId == userId && s.Status == CashRegisterStatus.Abierta);
        }

        /// <summary>
        /// Crea una nueva sesión de caja
        /// </summary>
        public async Task<CashRegisterSession> CreateAsync(CashRegisterSession session)
        {
            using var ctx = _factory.CreateDbContext();
            ctx.CashRegisterSessions.Add(session);
            await ctx.SaveChangesAsync();
            return session;
        }

        /// <summary>
        /// Actualiza una sesión existente
        /// </summary>
        public async Task UpdateAsync(CashRegisterSession session)
        {
            using var ctx = _factory.CreateDbContext();
            // Buscar la sesión existente para evitar problemas de tracking
            var existingSession = await ctx.CashRegisterSessions.FindAsync(session.SessionId);
            if (existingSession == null)
                throw new InvalidOperationException($"Sesión de caja con ID {session.SessionId} no encontrada");

            existingSession.UserId = session.UserId;
            existingSession.OpenDate = session.OpenDate;
            existingSession.CloseDate = session.CloseDate;
            existingSession.InitialBalance = session.InitialBalance;
            existingSession.ClosingBalanceReported = session.ClosingBalanceReported;
            existingSession.SystemBalance = session.SystemBalance;
            existingSession.OpeningBalanceReported = session.OpeningBalanceReported;
            existingSession.Status = session.Status;
            existingSession.CreatedBy = session.CreatedBy;
            existingSession.ClosedBy = session.ClosedBy;
            existingSession.Notes = session.Notes;

            await ctx.SaveChangesAsync();
        }

        /// <summary>
        /// Cierra una sesión de caja
        /// </summary>
        public async Task<bool> CloseSessionAsync(int sessionId, decimal reportedBalance, decimal systemBalance, int closedByUserId, string? notes = null)
        {
            var session = await GetByIdAsync(sessionId);
            if (session == null || session.Status != CashRegisterStatus.Abierta)
                return false;

            session.Close(reportedBalance, closedByUserId, notes);
            session.SystemBalance = systemBalance;   // F1: persistir el saldo del sistema (antes quedaba NULL)
            await UpdateAsync(session);
            return true;
        }

        /// <summary>
        /// Obtiene sesiones por rango de fechas
        /// </summary>
        public async Task<IEnumerable<CashRegisterSession>> GetSessionsByDateRangeAsync(DateTime startDate, DateTime endDate, int? userId = null)
        {
            using var ctx = _factory.CreateDbContext();
            var query = ctx.CashRegisterSessions
                .Include(s => s.User)
                .Include(s => s.CreatedByUser)
                .Include(s => s.ClosedByUser)
                .Include(s => s.Movements)   // la grilla del historial proyecta ventas/retiros desde Movements
                .Where(s => s.OpenDate >= startDate && s.OpenDate <= endDate);
            if (userId.HasValue)
                query = query.Where(s => s.UserId == userId.Value);
            return await query.OrderByDescending(s => s.OpenDate).ToListAsync();
        }

        /// <summary>
        /// Obtiene resumen de cajas por período
        /// </summary>
        // --- CORREGIDO: Cálculo seguro de Diferencia en SQL ---
        public async Task<object> GetSummaryByPeriodAsync(DateTime startDate, DateTime endDate)
        {
            using var ctx = _factory.CreateDbContext();
            var sessions = await ctx.CashRegisterSessions
                .Where(s => s.OpenDate >= startDate && s.OpenDate <= endDate && s.Status == CashRegisterStatus.Cerrada)
                .ToListAsync();

            return new
            {
                TotalSessions = sessions.Count,
                TotalInitialBalance = sessions.Sum(s => s.InitialBalance),
                TotalSystemBalance = sessions.Sum(s => s.SystemBalance ?? 0),
                TotalReportedBalance = sessions.Sum(s => s.ClosingBalanceReported ?? 0),

                // Calculamos la diferencia manualmente para asegurar que no falle
                TotalDifference = sessions.Sum(s => (s.ClosingBalanceReported ?? 0) - (s.SystemBalance ?? 0)),

                SessionsWithDifference = sessions.Count(s => ((s.ClosingBalanceReported ?? 0) - (s.SystemBalance ?? 0)) != 0),
                AverageDifference = sessions.Any(s => ((s.ClosingBalanceReported ?? 0) - (s.SystemBalance ?? 0)) != 0)
                                    ? sessions.Where(s => ((s.ClosingBalanceReported ?? 0) - (s.SystemBalance ?? 0)) != 0)
                                              .Average(s => Math.Abs((s.ClosingBalanceReported ?? 0) - (s.SystemBalance ?? 0)))
                                    : 0
            };
        }

        /// <summary>
        /// Verifica si un usuario tiene caja abierta
        /// </summary>
        public async Task<bool> HasOpenSessionAsync(int userId)
        {
            using var ctx = _factory.CreateDbContext();
            return await ctx.CashRegisterSessions
                .AnyAsync(s => s.UserId == userId && s.Status == CashRegisterStatus.Abierta);
        }

        /// <summary>
        /// Obtiene cualquier caja abierta (global, no por usuario específico)
        /// </summary>
        public async Task<CashRegisterSession?> GetAnyOpenSessionAsync()
        {
            using var ctx = _factory.CreateDbContext();
            return await ctx.CashRegisterSessions
                .Include(s => s.User)
                .Include(s => s.Movements)
                .FirstOrDefaultAsync(s => s.Status == CashRegisterStatus.Abierta);
        }

    }
}
