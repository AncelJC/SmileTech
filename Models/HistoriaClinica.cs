namespace SmileTech.Models
{
    public class HistoriaClinica
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }

        public int? CitaId { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string MotivoConsulta { get; set; }
        public string Diagnostico { get; set; }
        public string TratamientoRealizado { get; set; }
        public string Observaciones { get; set; }
        public string Recomendaciones { get; set; }

        public int OdontologoId { get; set; }
        public string NombreOdontologo { get; set; }

        public ICollection<DetalleHistoria> Detalles { get; set; } = new List<DetalleHistoria>();
    }
}
