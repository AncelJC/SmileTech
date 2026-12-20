using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SmileTech.Models
{
    public class AntecedenteMedico
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }

        [ValidateNever]
        public Paciente? Paciente { get; set; }

        public bool Alergias { get; set; }
        public string DetalleAlergias { get; set; } = string.Empty;

        public bool Diabetes { get; set; }
        public bool Hipertension { get; set; }
        public bool ProblemasCardiacos { get; set; }
        public bool Embarazo { get; set; }
        public bool Hemorragias { get; set; }

        public bool Fuma { get; set; }
        public bool ConsumeAlcohol { get; set; }

        public string MedicamentosActuales { get; set; } = string.Empty;
        public string Observaciones { get; set; } = string.Empty;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    }
}