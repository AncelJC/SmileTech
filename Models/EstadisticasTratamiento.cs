namespace SmileTech.Models
{
    public class EstadisticasTratamiento
    {
        public int TotalTratamientos { get; set; }

        public int TratamientosActivos { get; set; }

        public int TratamientosInactivos { get; set; }

        public decimal PrecioPromedio { get; set; }

        public decimal DuracionPromedio { get; set; }

        public string? TratamientoMasCostosoNombre { get; set; }

        public decimal? TratamientoMasCostosoPrecio { get; set; }
    }
}
