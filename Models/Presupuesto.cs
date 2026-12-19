
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmileTech.Models
{
    public class Presupuesto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un paciente.")]
        public int PacienteId { get; set; }

        public Paciente? Paciente { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 99999999.99)]
        public decimal Total { get; set; }

        [Required]
        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente";

        public string Observaciones { get; set; } = string.Empty;

        public ICollection<PresupuestoDetalle> Detalles { get; set; }
            = new List<PresupuestoDetalle>();
    }
}
