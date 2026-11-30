namespace SmileTech.Models
{
    public class AntecedenteMedico
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }

        public bool Alergias { get; set; }
        public string DetalleAlergias { get; set; }

        public bool Diabetes { get; set; }
        public bool Hipertension { get; set; }
        public bool ProblemasCardiacos { get; set; }
        public bool Embarazo { get; set; }
        public bool Hemorragias { get; set; }

        public bool Fuma { get; set; }
        public bool ConsumeAlcohol { get; set; }

        public string MedicamentosActuales { get; set; }
        public string Observaciones { get; set; }

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    }
}
