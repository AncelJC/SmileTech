
using Microsoft.Data.SqlClient;
using SmileTech.ViewModels;
using System.Data;

namespace SmileTech.Repository
{
    public class HomeRepository
    {
        private readonly string _connectionString;

        public HomeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la conexión DefaultConnection.");
        }

        public async Task<HomeViewModel> ObtenerDashboardAsync()
        {
            var dashboard = new HomeViewModel();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(
                "dbo.usp_DashboardSmileTech", connection);

            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            // RESULTADO 1: Indicadores
            if (await reader.ReadAsync())
            {
                dashboard.TotalPacientes =
                    Convert.ToInt32(reader["TotalPacientes"]);

                dashboard.CitasHoy =
                    Convert.ToInt32(reader["CitasHoy"]);

                dashboard.OdontologosActivos =
                    Convert.ToInt32(reader["OdontologosActivos"]);

                dashboard.IngresosMes =
                    Convert.ToDecimal(reader["IngresosMes"]);
            }

            // RESULTADO 2: Ingresos mensuales
            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    dashboard.IngresosMensuales.Add(
                        new IngresoMensualViewModel
                        {
                            Mes = reader["Mes"]?.ToString() ?? "",
                            Total = Convert.ToDecimal(reader["Total"])
                        });
                }
            }

            // RESULTADO 3: Próximas citas
            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    dashboard.ProximasCitas.Add(
                        new ProximaCitaViewModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FechaHora = Convert.ToDateTime(reader["FechaHora"]),
                            Paciente = reader["Paciente"]?.ToString() ?? "",
                            Odontologo = reader["Odontologo"]?.ToString() ?? "",
                            Motivo = reader["Motivo"]?.ToString() ?? "",
                            Estado = reader["Estado"]?.ToString() ?? "",
                            DuracionMinutos = Convert.ToInt32(
                                reader["DuracionMinutos"])
                        });
                }
            }

            return dashboard;
        }
    }
}
