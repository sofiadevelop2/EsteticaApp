using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidad
{
    public class ProfessionalSchedule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ScheduleId { get; set; }

        [ForeignKey("Professional")]
        public int ProfessionalId { get; set; }
        public virtual Professional Professional { get; set; }

        [Required]
        public int DayOfWeek { get; set; } // 1 = Lunes, 2 = Martes, etc.

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan EndTime { get; set; }

        [Required]
        public bool IsWorkingDay { get; set; }

        [NotMapped]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [NotMapped]
        public DateTime? UpdatedAt { get; set; }
    }
}
