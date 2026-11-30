using System.ComponentModel.DataAnnotations.Schema;

namespace SmileTech.Models
{
    public class DetalleHistoria
    {
        public int Id { get; set; }

        public int HistoriaClinicaId { get; set; }
        public HistoriaClinica HistoriaClinica { get; set; }

        public string Procedimiento { get; set; }
        public string PiezaDental { get; set; }  // Ej: "18", "24"
        public string Observacion { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }
    }
}
