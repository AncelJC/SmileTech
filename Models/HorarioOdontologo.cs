using System.ComponentModel.DataAnnotations;

namespace SmileTech.Models
{
    public class HorarioOdontologo
    {
        public int Id { get; set; }

        [Required]
        public int OdontologoId { get; set; }

        public Odontologo? Odontologo { get; set; }

        [Required]
        public DayOfWeek DiaSemana { get; set; }

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        public bool Activo { get; set; } = true;
    }
}