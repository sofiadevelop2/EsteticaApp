using System;

namespace CapaEntidad
{
    public class BloqueoHorario
    {
        public int IdBloqueo { get; set; }
        public string Motivo { get; set; }
        public int IdProfesional { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
