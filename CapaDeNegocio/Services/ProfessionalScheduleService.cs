using CapaDeDatos.Repositories;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using CapaDeDatos;

namespace CapaDeNegocio.Services
{
    public class ProfessionalScheduleService
    {
        private readonly ProfessionalScheduleRepository _scheduleRepository;
        private readonly ProfessionalRepository _professionalRepository;

        public event Action? OnHorariosChanged;

        public ProfessionalScheduleService(ProfessionalScheduleRepository scheduleRepository, ProfessionalRepository professionalRepository)
        {
            _scheduleRepository = scheduleRepository ?? throw new ArgumentNullException(nameof(scheduleRepository));
            _professionalRepository = professionalRepository ?? throw new ArgumentNullException(nameof(professionalRepository));
        }

        public List<ProfessionalSchedule> ObtenerHorariosPorProfesional(int professionalId)
        {
            return _scheduleRepository.ObtenerHorariosPorProfesional(professionalId);
        }

        public void GuardarHorariosProfesional(int professionalId, List<ProfessionalSchedule> horarios)
        {
            var profesional = _professionalRepository.ObtenerPorId(professionalId);
            if (profesional == null)
            {
                throw new Exception("El profesional no existe.");
            }

            // Validaciones básicas de negocio
            var agendaInicio = TimeSpan.FromHours(6);
            var agendaFin    = TimeSpan.FromHours(21);

            foreach(var horario in horarios)
            {
                if(horario.IsWorkingDay)
                {
                    if(horario.StartTime >= horario.EndTime)
                    {
                        throw new Exception($"El horario de inicio debe ser menor al horario de fin para el día {ObtenerNombreDia(horario.DayOfWeek)}.");
                    }

                    if (horario.StartTime < agendaInicio || horario.EndTime > agendaFin)
                    {
                        throw new Exception($"El horario para el día {ObtenerNombreDia(horario.DayOfWeek)} debe estar entre el rango de la agenda (06:00 - 21:00).");
                    }
                }
            }

            _scheduleRepository.GuardarHorariosProfesional(professionalId, horarios);
            OnHorariosChanged?.Invoke();
        }

        public bool EsHorarioLaboral(int professionalId, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            var horarios = _scheduleRepository.ObtenerHorariosPorProfesional(professionalId);
            
            // Si el profesional no tiene ningún horario configurado, asumimos que siempre puede atender (o rechazar, depende la regla de negocio). 
            // Para ser estrictos: Si no hay horario, NO atiende.
            // Pero como esta feature es nueva, podríamos ser retrocompatibles. 
            // Si la lista está vacía, dejémoslo pasar o bloqueemos. Se asume que bloquearemos a menos que tenga el horario configurado.
            if (!horarios.Any())
            {
                // Sin horario configurado → el profesional atiende siempre (retrocompatible)
                return true;
            }

            // DayOfWeek en C#: Domingo = 0. En nuestra tabla, decidamos que Lunes = 1, Domingo = 7 para mejor UX, o seguir C#.
            // Asumiremos C# map: (int)fecha.DayOfWeek (0 a 6).
            int dayOfWeekInt = (int)fecha.DayOfWeek;
            
            // Convertir Domingo(0) a 7 para que coincida con la UI (Lunes = 1, Domingo = 7)
            if (dayOfWeekInt == 0) dayOfWeekInt = 7;

            var horarioDia = horarios.FirstOrDefault(h => h.DayOfWeek == dayOfWeekInt);

            if (horarioDia == null || !horarioDia.IsWorkingDay)
            {
                return false; // No trabaja este día
            }

            // Validar que el turno entero esté dentro del rango laboral
            if (horaInicio < horarioDia.StartTime || horaFin > horarioDia.EndTime)
            {
                return false; // Fuera del horario de atención
            }

            return true;
        }

        public string ObtenerNombreDia(int dia)
        {
            switch (dia)
            {
                case 1: return "Lunes";
                case 2: return "Martes";
                case 3: return "Miércoles";
                case 4: return "Jueves";
                case 5: return "Viernes";
                case 6: return "Sábado";
                case 7: return "Domingo";
                default: return "Desconocido";
            }
        }
    }
}
