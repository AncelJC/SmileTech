namespace SmileTech.Models
{
    public class Odontograma
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string Observaciones { get; set; }

        public ICollection<PiezaDental> Piezas { get; set; } = new List<PiezaDental>();
    }
}
