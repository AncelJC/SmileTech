namespace SmileTech.Models
{
    public class MovimientoInventario
    {
        public int Id { get; set; }

        public int MaterialId { get; set; }
        public Material Material { get; set; }

        // Entrada / Salida
        public string Tipo { get; set; }

        public int Cantidad { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string Motivo { get; set; }

        public string UsuarioResponsable { get; set; }
    }
}
