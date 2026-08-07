using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos.Repositories
{
    public class ProfessionalScheduleRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;

        public ProfessionalScheduleRepository(IDbContextFactory<SpaContext> factory)
        {
            _factory = factory;
        }

        public void Add(ProfessionalSchedule entity)
        {
            using var ctx = _factory.CreateDbContext();
            ctx.ProfessionalSchedules.Add(entity);
            ctx.SaveChanges();
        }

        public void Delete(int id)
        {
            using var ctx = _factory.CreateDbContext();
            var schedule = ctx.ProfessionalSchedules.Find(id);
            if (schedule != null)
            {
                ctx.ProfessionalSchedules.Remove(schedule);
                ctx.SaveChanges();
            }
        }

        public void Update(ProfessionalSchedule entity)
        {
            using var ctx = _factory.CreateDbContext();
            ctx.ProfessionalSchedules.Update(entity);
            ctx.SaveChanges();
        }

        public List<ProfessionalSchedule> ObtenerHorariosPorProfesional(int professionalId)
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.ProfessionalSchedules
                      .AsNoTracking()
                      .Where(ps => ps.ProfessionalId == professionalId)
                      .OrderBy(ps => ps.DayOfWeek)
                      .ToList();
        }

        /// <summary>
        /// Borra los horarios actuales e inserta los nuevos en bloque.
        /// </summary>
        public void GuardarHorariosProfesional(int professionalId, List<ProfessionalSchedule> horarios)
        {
            using var ctx = _factory.CreateDbContext();
            using var transaction = (ctx.Database.CurrentTransaction == null && System.Transactions.Transaction.Current == null)
                ? ctx.Database.BeginTransaction()
                : null;
            try
            {
                var actuales = ctx.ProfessionalSchedules
                                  .Where(ps => ps.ProfessionalId == professionalId)
                                  .ToList();

                ctx.ProfessionalSchedules.RemoveRange(actuales);

                if (horarios != null && horarios.Any())
                    ctx.ProfessionalSchedules.AddRange(horarios);

                ctx.SaveChanges();
                transaction?.Commit();
            }
            catch
            {
                transaction?.Rollback();
                throw;
            }
        }
    }
}
