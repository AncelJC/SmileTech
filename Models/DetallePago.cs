using System.ComponentModel.DataAnnotations.Schema;

namespace SmileTech.Models
{
    public class DetallePago
    {
        public int Id { get; set; }

        public int PagoId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public Pago Pago { get; set; }

        public string Concepto { get; set; }

        public int? TratamientoId { get; set; }

        public int Cantidad { get; set; } = 1;

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }
    }
}
