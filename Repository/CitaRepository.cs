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
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión DefaultConnection.");
        }

        // ============================================
        // 1. LISTA PAGINADA: sp_listarPaginados_citas
        // ============================================
        public async Task<(List<Cita> citas, int totalRegistros)> ObtenerCitasPaginadosSP(int page, int pageSize, string buscar = null, string estado = null)
        {
            var lista = new List<Cita>();
            var sql = "sp_listarPaginados_citas";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add("@page", SqlDbType.Int).Value = page;
                cmd.Parameters.Add("@pageSize", SqlDbType.Int).Value = pageSize;
                cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado.Trim();
                cmd.Parameters.Add("@Buscar", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(buscar) ? DBNull.Value : buscar.Trim();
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

        // ============================================
        // 2. LISTA COMPLETA: sp_listar_citas
        // ============================================
        public async Task<List<Cita>> ObtenerCitasSP(string estado = null, int? pacienteId = null, int? odontologoId = null)
        {
            var lista = new List<Cita>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_listar_citas", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado.Trim();
                cmd.Parameters.Add("@PacienteId", SqlDbType.Int).Value =
                    (object)pacienteId ?? DBNull.Value;
                cmd.Parameters.Add("@OdontologoId", SqlDbType.Int).Value =
                    (object)odontologoId ?? DBNull.Value;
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

        // ============================================
        // 3. OBTENER POR ID: sp_obtenerPorId_citas
        // ============================================
        public async Task<Cita> ObtenerPorId(int id)
        {
            Cita cita = null;
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_obtenerPorId_citas", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        cita = new Cita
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
                        };
                    }
                }
            }
            return cita;
        }

        // ============================================
        // 4. REGISTRAR CITA: sp_insertar_citas
        // Devuelve el Id generado. Lanza SqlException con:
        //   50001 paciente no existe, 50002 odontólogo no existe,
        //   50003 horario traslapado, 50004 motivo obligatorio,
        //   50005 estado inválido, 50006 fecha obligatoria,
        //   50007 duración fuera de rango, 50008 fecha pasada.
        // ============================================
        public async Task<int> InsertarCita(Cita cita)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_insertar_citas", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@PacienteId", SqlDbType.Int).Value = cita.PacienteId;
                cmd.Parameters.Add("@OdontologoId", SqlDbType.Int).Value = cita.OdontologoId;
                cmd.Parameters.Add("@FechaHora", SqlDbType.DateTime2).Value = cita.FechaHora;
                cmd.Parameters.Add("@DuracionMinutos", SqlDbType.Int).Value = cita.DuracionMinutos;
                cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = cita.Estado ?? "Pendiente";
                cmd.Parameters.Add("@Motivo", SqlDbType.NVarChar).Value = cita.Motivo?.Trim() ?? "";
                cmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar).Value = cita.Observaciones?.Trim() ?? "";
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = cita.Activo;

                await conn.OpenAsync();
                object resultado = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(resultado);
            }
        }

        // ============================================
        // 5. ACTUALIZAR CITA: sp_actualizar_citas
        // Lanza SqlException con los mismos códigos que
        // sp_insertar_citas (sin la fecha pasada).
        // ============================================
        public async Task<bool> ActualizarCita(Cita cita)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_actualizar_citas", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = cita.Id;
                cmd.Parameters.Add("@PacienteId", SqlDbType.Int).Value = cita.PacienteId;
                cmd.Parameters.Add("@OdontologoId", SqlDbType.Int).Value = cita.OdontologoId;
                cmd.Parameters.Add("@FechaHora", SqlDbType.DateTime2).Value = cita.FechaHora;
                cmd.Parameters.Add("@DuracionMinutos", SqlDbType.Int).Value = cita.DuracionMinutos;
                cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = cita.Estado ?? "Pendiente";
                cmd.Parameters.Add("@Motivo", SqlDbType.NVarChar).Value = cita.Motivo?.Trim() ?? "";
                cmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar).Value = cita.Observaciones?.Trim() ?? "";
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = cita.Activo;

                await conn.OpenAsync();
                object resultado = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(resultado) > 0;
            }
        }

        // ============================================
        // 6. CAMBIAR ESTADO DE LA CITA:
        //    sp_cambiarEstado_citas
        // ============================================
        public async Task<bool> CambiarEstadoCita(int id, string estado)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_cambiarEstado_citas", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = estado;

                await conn.OpenAsync();
                object resultado = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(resultado) > 0;
            }
        }
    }
}
