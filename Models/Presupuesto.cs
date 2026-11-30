using System.ComponentModel.DataAnnotations.Schema;

namespace SmileTech.Models
{
    public class Presupuesto
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        // Pendiente, Aprobado, Rechazado, Vencido
        public string Estado { get; set; } = "Pendiente";

        public string Observaciones { get; set; }

        public ICollection<PresupuestoDetalle> Detalles { get; set; } = new List<PresupuestoDetalle>();
    }
}
