using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmileTech.Models
{
    public class Tratamiento
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public int CategoriaTratamientoId { get; set; }
 
        public CategoriaTratamiento? CategoriaTratamiento { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 999999)]
        public decimal Precio { get; set; }

        public int DuracionMinutos { get; set; } = 30;

        public bool Activo { get; set; } = true;

        [NotMapped]
        public string? ImagenUrl { get; set; }
    }
}
