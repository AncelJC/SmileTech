using System.ComponentModel.DataAnnotations.Schema;

namespace SmileTech.Models
{
    public class Pago
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }

        public int? CitaId { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        // Efectivo, Tarjeta, Transferencia, Yape/Plin, etc.
        public string MetodoPago { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal MontoPagado { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Saldo { get; set; }

        // Pendiente, Pagado, Anulado
        public string Estado { get; set; } = "Pendiente";

        public string Observaciones { get; set; }

        public ICollection<DetallePago> Detalles { get; set; } = new List<DetallePago>();
    }
}
