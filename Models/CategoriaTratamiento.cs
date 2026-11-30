using System.ComponentModel.DataAnnotations;

namespace SmileTech.Models
{
    public class CategoriaTratamiento
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }  // Ortodoncia, Endodoncia, etc.

        public string Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
    }
}
