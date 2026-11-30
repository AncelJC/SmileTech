using Microsoft.AspNetCore.Mvc.Rendering;

namespace SmileTech.Helpers
{
    public static class DiaSemanaHelper
    {
        public static string ObtenerNombreEs(this DayOfWeek dia) => dia switch
        {
            DayOfWeek.Sunday => "Domingo",
            DayOfWeek.Monday => "Lunes",
            DayOfWeek.Tuesday => "Martes",
            DayOfWeek.Wednesday => "Miércoles",
            DayOfWeek.Thursday => "Jueves",
            DayOfWeek.Friday => "Viernes",
            DayOfWeek.Saturday => "Sábado",
            _ => dia.ToString()
        };

        public static SelectList ObtenerSelectList(object? selectedValue = null)
        {
            var dias = Enum.GetValues<DayOfWeek>()
                .Select(d => new
                {
                    Id = (int)d,
                    Nombre = d.ObtenerNombreEs()
                })
                .ToList();

            return new SelectList(dias, "Id", "Nombre", selectedValue);
        }
    }
}