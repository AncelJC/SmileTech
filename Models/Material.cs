using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmileTech.Models
{
    public class Material
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        [StringLength(50)]
        public string UnidadMedida { get; set; }  // cajas, unidades, ml, etc.

        public int StockActual { get; set; }

        public int StockMinimo { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioCompra { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<MovimientoInventario> Movimientos { get; set; } = new List<MovimientoInventario>();
    }
}
