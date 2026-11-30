using System.ComponentModel.DataAnnotations.Schema;

namespace SmileTech.Models
{
    public class PresupuestoDetalle
    {
        public int Id { get; set; }

        public int PresupuestoId { get; set; }
        public Presupuesto Presupuesto { get; set; }

        public string Descripcion { get; set; }
        public int? TratamientoId { get; set; }
        
        public int Cantidad { get; set; } = 1;

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }
    }
}
