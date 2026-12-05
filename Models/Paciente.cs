using System.ComponentModel.DataAnnotations;

namespace SmileTech.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [StringLength(100)]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s'\-]+$",
            ErrorMessage = "Los nombres solo pueden contener letras y espacios.")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(100)]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s'\-]+$",
            ErrorMessage = "Los apellidos solo pueden contener letras y espacios.")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "El documento de identidad es obligatorio.")]
        [StringLength(20)]
        [RegularExpression(@"^[0-9]{6,20}$",
            ErrorMessage = "El documento de identidad debe contener solo números (entre 6 y 20 dígitos).")]
        public string DocumentoIdentidad { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^[MF]$",
            ErrorMessage = "El sexo solo puede ser M (masculino) o F (femenino).")]
        public string Sexo { get; set; }  // M / F

        [StringLength(200)]
        public string Direccion { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^[0-9]{6,20}$",
            ErrorMessage = "El teléfono debe contener solo números (entre 6 y 20 dígitos).")]
        [DataType(DataType.PhoneNumber)]
        public string Telefono { get; set; }

        [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
        [StringLength(150)]
        public string Email { get; set; }

        [StringLength(100)]
        public string Ocupacion { get; set; }

        [StringLength(100)]
        public string ContactoEmergencia { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^[0-9]{6,20}$",
            ErrorMessage = "El teléfono de emergencia debe contener solo números (entre 6 y 20 dígitos).")]
        [DataType(DataType.PhoneNumber)]
        public string TelefonoEmergencia { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación.
        // Nullable (?): son propiedades de navegación que NO llegan del
        // formulario. Con <Nullable>enable</Nullable>, MVC agrega un
        // [Required] implícito a las propiedades de referencia no-nullables,
        // lo que generaba el error "The AntecedenteMedico field is required"
        // al guardar. El SP sp_insertar_pacientes no recibe estos campos.
        public AntecedenteMedico? AntecedenteMedico { get; set; }
        public ICollection<Cita>? Citas { get; set; } = new List<Cita>();
        public ICollection<HistoriaClinica>? HistoriasClinicas { get; set; } = new List<HistoriaClinica>();
    }
}
