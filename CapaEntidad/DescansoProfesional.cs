using System;

namespace CapaEntidad
{
    public class DescansoProfesional
    {
        public int IdDescanso { get; set; }
        public int IdHorario { get; set; }
        public TimeSpan InicioDescanso { get; set; }
        public TimeSpan FinDescanso { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
