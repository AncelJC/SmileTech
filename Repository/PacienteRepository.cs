using Microsoft.Data.SqlClient;
using SmileTech.Models;
using System.Data;

namespace SmileTech.Repository
{
    public class PacienteRepository
    {
        private readonly string _connectionString;

        public PacienteRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // Lista paginada con stored procedure: sp_listarPaginados_pacientes
        public async Task<(List<Paciente> pacientes, int totalRegistros)> ObtenerPacientesPaginadosSP(int page, int pageSize, string buscar = null)
        {
            var lista = new List<Paciente>();
            var sql = "sp_listarPaginados_pacientes";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);
                cmd.Parameters.AddWithValue("@Buscar", (object)buscar ?? DBNull.Value);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    // 1. Resultado: página actual
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new Paciente
                        {
                            Id = reader.GetInt32(0),
                            Nombres = reader.GetString(1),
                            Apellidos = reader.GetString(2),
                            DocumentoIdentidad = reader.GetString(3),
                            FechaNacimiento = reader.GetDateTime(4),
                            Sexo = reader.GetString(5),
                            Direccion = reader.GetString(6),
                            Telefono = reader.GetString(7),
                            Email = reader.GetString(8),
                            Ocupacion = reader.GetString(9),
                            ContactoEmergencia = reader.GetString(10),
                            TelefonoEmergencia = reader.GetString(11),
                            Activo = reader.GetBoolean(12),
                            FechaRegistro = reader.GetDateTime(13)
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

        // Lista completa con stored procedure: sp_listar_pacientes
        public async Task<List<Paciente>> ObtenerPacientesSP(string buscar = null, bool? soloActivos = null)
        {
            var lista = new List<Paciente>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_listar_pacientes", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Buscar", (object)buscar ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SoloActivos", (object)soloActivos ?? DBNull.Value);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new Paciente
                        {
                            Id = reader.GetInt32(0),
                            Nombres = reader.GetString(1),
                            Apellidos = reader.GetString(2),
                            DocumentoIdentidad = reader.GetString(3),
                            FechaNacimiento = reader.GetDateTime(4),
                            Sexo = reader.GetString(5),
                            Telefono = reader.GetString(7),
                            Email = reader.GetString(8),
                            Activo = reader.GetBoolean(12),
                            FechaRegistro = reader.GetDateTime(13)
                        });
                    }
                }
            }
            return lista;
        }
    }
}
