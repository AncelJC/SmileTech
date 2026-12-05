using System.ComponentModel.DataAnnotations;

namespace SmileTech.Models
{
    public class Odontologo
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombres { get; set; }

        [Required, StringLength(100)]
        public string Apellidos { get; set; }

        [Required, StringLength(20)]
        public string DocumentoIdentidad { get; set; }

        [Required, StringLength(50)]
        public string NumeroColegiatura { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }

        [EmailAddress, StringLength(150)]
        public string Email { get; set; }

        public int EspecialidadId { get; set; }

        // Navegación nullable: evita el [Required] implícito de MVC.
        public Especialidad? Especialidad { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación nullable: no llegan del formulario y evitan el
        // [Required] implícito de MVC con Nullable=enable.
        public ICollection<Cita>? Citas { get; set; } = new List<Cita>();
        public ICollection<HorarioOdontologo>? Horarios { get; set; } = new List<HorarioOdontologo>();
    }
}
