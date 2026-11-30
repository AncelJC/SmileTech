using Microsoft.Data.SqlClient;
using SmileTech.Models;
using System.Data;

namespace SmileTech.Repository
{
    public class CitaRepository
    {
        private readonly string _connectionString;

        public CitaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // Lista paginada con stored procedure: sp_listarPaginados_citas
        public async Task<(List<Cita> citas, int totalRegistros)> ObtenerCitasPaginadosSP(int page, int pageSize, string buscar = null, string estado = null)
        {
            var lista = new List<Cita>();
            var sql = "sp_listarPaginados_citas";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);
                cmd.Parameters.AddWithValue("@Estado", (object)estado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Buscar", (object)buscar ?? DBNull.Value);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    // 1. Resultado: página actual
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new Cita
                        {
                            Id = reader.GetInt32(0),
                            PacienteId = reader.GetInt32(1),
                            NombrePaciente = reader.GetString(2),
                            OdontologoId = reader.GetInt32(3),
                            NombreOdontologo = reader.GetString(4),
                            NombreEspecialidad = reader.GetString(5),
                            FechaHora = reader.GetDateTime(6),
                            DuracionMinutos = reader.GetInt32(7),
                            Estado = reader.GetString(8),
                            Motivo = reader.GetString(9),
                            Observaciones = !reader.IsDBNull(10) ? reader.GetString(10) : null,
                            FechaCreacion = reader.GetDateTime(11),
                            FechaModificacion = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                            Activo = reader.GetBoolean(13)
                        });
                    }

                    // 2. Resultado: total de registros
                    await reader.NextResultAsync();
                    int total = 0;
                    if (await reader.ReadAsync())
                    {
                        total = reader.GetInt32(0);
                    }
                    return (lista, total);
                }
            }
        }

        // Lista completa con stored procedure: sp_listar_citas
        public async Task<List<Cita>> ObtenerCitasSP(string estado = null, int? pacienteId = null, int? odontologoId = null)
        {
            var lista = new List<Cita>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_listar_citas", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Estado", (object)estado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PacienteId", (object)pacienteId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OdontologoId", (object)odontologoId ?? DBNull.Value);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new Cita
                        {
                            Id = reader.GetInt32(0),
                            PacienteId = reader.GetInt32(1),
                            NombrePaciente = reader.GetString(2),
                            OdontologoId = reader.GetInt32(3),
                            NombreOdontologo = reader.GetString(4),
                            NombreEspecialidad = reader.GetString(5),
                            FechaHora = reader.GetDateTime(6),
                            DuracionMinutos = reader.GetInt32(7),
                            Estado = reader.GetString(8),
                            Motivo = reader.GetString(9),
                            Observaciones = !reader.IsDBNull(10) ? reader.GetString(10) : null,
                            FechaCreacion = reader.GetDateTime(11),
                            FechaModificacion = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                            Activo = reader.GetBoolean(13)
                        });
                    }
                }
            }
            return lista;
        }
    }
}
