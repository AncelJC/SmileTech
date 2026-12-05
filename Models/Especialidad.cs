using System.ComponentModel.DataAnnotations;

namespace SmileTech.Models
{
    public class Especialidad
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }  // Ortodoncia, Endodoncia, etc.

        // Nullable: no es obligatoria en el formulario y evita el
        // [Required] implícito de MVC con Nullable=enable.
        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        // Navegación nullable: NO se bindea desde el formulario.
        // Con Nullable=enable, MVC agrega un [Required] implícito a las
        // propiedades de referencia no-nullables ("The Odontologos field
        // is required"). El Bind del controlador tampoco la incluye.
        public ICollection<Odontologo>? Odontologos { get; set; } = new List<Odontologo>();
    }
}
