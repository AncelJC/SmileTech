namespace SmileTech.Models
{
    public class EstadisticasCategoriaTratamiento
    {
        // Estadísticas de categorías
        public int TotalCategorias { get; set; }

        public int CategoriasActivas { get; set; }

        public int CategoriasInactivas { get; set; }

        // Estadísticas de tratamientos
        public int TotalTratamientos { get; set; }

        public int TratamientosActivos { get; set; }

        public int TratamientosInactivos { get; set; }

        // Categorías sin tratamientos
        public int CategoriasSinTratamientos { get; set; }
    }
}
