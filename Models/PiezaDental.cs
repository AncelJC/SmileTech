namespace SmileTech.Models
{
    public class PiezaDental
    {
        public int Id { get; set; }

        public int OdontogramaId { get; set; }
        public Odontograma Odontograma { get; set; }

        // Numeración FDI (11-48)
        public string NumeroPieza { get; set; }

        // Estado: Sano, Caries, Obturado, Extraido, Corona, Endodoncia, etc.
        public string Estado { get; set; }

        // Superficies afectadas: O, M, D, V, L (oclusal, mesial, distal, vestibular, lingual)
        public string Superficies { get; set; }

        public string Observaciones { get; set; }
    }
}
