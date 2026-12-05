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
        // Navegación nullable: no llega del formulario y con Nullable=enable
        // MVC le agrega un [Required] implícito que generaba el error
        // "The Categoria field is required" al crear/editar un tratamiento.
        public CategoriaTratamiento? Categoria { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 999999)]
        public decimal Precio { get; set; }

        public int DuracionMinutos { get; set; } = 30;

        public bool Activo { get; set; } = true;

        // URL de imagen para el catálogo visual. NotMapped: no existe aún
        // como columna en la BD; si queda vacía la vista muestra una imagen
        // por defecto (o el icono de Bootstrap).
        [NotMapped]
        public string? ImagenUrl { get; set; }
    }
}
