using System.ComponentModel.DataAnnotations;

namespace SmileTech.Models
{
    public class Rol
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; }  // Admin, Odontologo, Recepcionista

        public string Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<UsuarioRol> UsuarioRoles { get; set; } = new List<UsuarioRol>();
    }
}
