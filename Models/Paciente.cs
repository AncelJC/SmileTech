using System.ComponentModel.DataAnnotations;

namespace SmileTech.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombres { get; set; }

        [Required, StringLength(100)]
        public string Apellidos { get; set; }

        [Required, StringLength(20)]
        public string DocumentoIdentidad { get; set; }

        public DateTime FechaNacimiento { get; set; }

        [StringLength(20)]
        public string Sexo { get; set; }  // M / F

        [StringLength(200)]
        public string Direccion { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }

        [EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [StringLength(100)]
        public string Ocupacion { get; set; }

        [StringLength(100)]
        public string ContactoEmergencia { get; set; }

        [StringLength(20)]
        public string TelefonoEmergencia { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación
        public AntecedenteMedico AntecedenteMedico { get; set; }
        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
        public ICollection<HistoriaClinica> HistoriasClinicas { get; set; } = new List<HistoriaClinica>();
    }
}
