using System;

namespace CapaEntidad
{
    public class HorarioProfesional
    {
        public int IdHorario { get; set; }
        public int IdProfesional { get; set; }
        public string DiaSemana { get; set; }
        public bool Abierto { get; set; }
        public TimeSpan? InicioJornada { get; set; }
        public TimeSpan? FinJornada { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
