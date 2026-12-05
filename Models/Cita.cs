using System.ComponentModel.DataAnnotations;

namespace SmileTech.Models
{
    public class Cita
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un paciente.")]
        public int PacienteId { get; set; }
        // Navegación nullable: no llegan del formulario y evitan el
        // [Required] implícito de MVC con Nullable=enable.
        public Paciente? Paciente { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un odontólogo.")]
        public int OdontologoId { get; set; }
        public Odontologo? Odontologo { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha y hora")]
        public DateTime FechaHora { get; set; }

        [Range(1, 600, ErrorMessage = "La duración debe estar entre 1 y 600 minutos.")]
        [Display(Name = "Duración (minutos)")]
        public int DuracionMinutos { get; set; } = 30;

        // Estado: Pendiente, Confirmada, EnCurso, Atendida, Cancelada, NoAsistio
        [RegularExpression(@"^(Pendiente|Confirmada|EnCurso|Atendida|Cancelada|NoAsistio)$",
            ErrorMessage = "El estado de la cita no es válido.")]
        public string Estado { get; set; } = "Pendiente";

        [Required(ErrorMessage = "El motivo de la cita es obligatorio.")]
        [StringLength(500, ErrorMessage = "El motivo no puede exceder los 500 caracteres.")]
        public string Motivo { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder los 500 caracteres.")]
        public string Observaciones { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaModificacion { get; set; }

        public bool Activo { get; set; } = true;

        // Campos calculados desde los stored procedures (no se mapean a la BD)
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string? NombrePaciente { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string? NombreOdontologo { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string? NombreEspecialidad { get; set; }
    }
}
