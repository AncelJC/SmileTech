
using System;

namespace SmileTech.ViewModels
{
    public class HomeViewModel
    {
        public int TotalPacientes { get; set; }
        public int CitasHoy { get; set; }
        public int OdontologosActivos { get; set; }
        public decimal IngresosMes { get; set; }

        public List<IngresoMensualViewModel> IngresosMensuales { get; set; } = new();
        public List<ProximaCitaViewModel> ProximasCitas { get; set; } = new();
    }

    public class IngresoMensualViewModel
    {
        public string Mes { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }

    public class ProximaCitaViewModel
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Paciente { get; set; } = string.Empty;
        public string Odontologo { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public int DuracionMinutos { get; set; }
    }
}
