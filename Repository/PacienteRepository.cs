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
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión DefaultConnection.");
        }

        // ============================================
        // 1. LISTA PAGINADA: sp_listarPaginados_pacientes
        // ============================================
        public async Task<(List<Paciente> pacientes, int totalRegistros)> ObtenerPacientesPaginadosSP(int page, int pageSize, string buscar = null)
        {
            var lista = new List<Paciente>();
            var sql = "sp_listarPaginados_pacientes";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add("@page", SqlDbType.Int).Value = page;
                cmd.Parameters.Add("@pageSize", SqlDbType.Int).Value = pageSize;
                cmd.Parameters.Add("@Buscar", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(buscar) ? DBNull.Value : buscar.Trim();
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

        // ============================================
        // 2. LISTA COMPLETA: sp_listar_pacientes
        // ============================================
        public async Task<List<Paciente>> ObtenerPacientesSP(string buscar = null, bool? soloActivos = null)
        {
            var lista = new List<Paciente>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_listar_pacientes", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add("@Buscar", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(buscar) ? DBNull.Value : buscar.Trim();
                cmd.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value =
                    (object)soloActivos ?? DBNull.Value;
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
                }
            }
            return lista;
        }

        // ============================================
        // 3. OBTENER POR ID: sp_obtenerPorId_pacientes
        // ============================================
        public async Task<Paciente> ObtenerPorId(int id)
        {
            Paciente paciente = null;
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_obtenerPorId_pacientes", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        paciente = new Paciente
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
                        };
                    }
                }
            }
            return paciente;
        }

        // ============================================
        // 4. REGISTRAR PACIENTE: sp_insertar_pacientes
        // Devuelve el Id generado. Lanza SqlException si
        // el documento ya existe (error 50001 del SP).
        // ============================================
        public async Task<int> InsertarPaciente(Paciente paciente)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_insertar_pacientes", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100).Value = paciente.Nombres?.Trim() ?? "";
                cmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100).Value = paciente.Apellidos?.Trim() ?? "";
                cmd.Parameters.Add("@DocumentoIdentidad", SqlDbType.NVarChar, 20).Value = paciente.DocumentoIdentidad?.Trim() ?? "";
                cmd.Parameters.Add("@FechaNacimiento", SqlDbType.DateTime2).Value = paciente.FechaNacimiento;
                cmd.Parameters.Add("@Sexo", SqlDbType.NVarChar, 20).Value = (object)paciente.Sexo ?? "";
                cmd.Parameters.Add("@Direccion", SqlDbType.NVarChar, 200).Value = (object)paciente.Direccion ?? "";
                cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20).Value = (object)paciente.Telefono ?? "";
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (object)paciente.Email ?? "";
                cmd.Parameters.Add("@Ocupacion", SqlDbType.NVarChar, 100).Value = (object)paciente.Ocupacion ?? "";
                cmd.Parameters.Add("@ContactoEmergencia", SqlDbType.NVarChar, 100).Value = (object)paciente.ContactoEmergencia ?? "";
                cmd.Parameters.Add("@TelefonoEmergencia", SqlDbType.NVarChar, 20).Value = (object)paciente.TelefonoEmergencia ?? "";
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = paciente.Activo;

                await conn.OpenAsync();
                object resultado = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(resultado);
            }
        }

        // ============================================
        // 5. ACTUALIZAR PACIENTE: sp_actualizar_pacientes
        // Lanza SqlException si otro paciente ya usa el
        // documento (error 50001 del SP).
        // ============================================
        public async Task<bool> ActualizarPaciente(Paciente paciente)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_actualizar_pacientes", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = paciente.Id;
                cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100).Value = paciente.Nombres?.Trim() ?? "";
                cmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100).Value = paciente.Apellidos?.Trim() ?? "";
                cmd.Parameters.Add("@DocumentoIdentidad", SqlDbType.NVarChar, 20).Value = paciente.DocumentoIdentidad?.Trim() ?? "";
                cmd.Parameters.Add("@FechaNacimiento", SqlDbType.DateTime2).Value = paciente.FechaNacimiento;
                cmd.Parameters.Add("@Sexo", SqlDbType.NVarChar, 20).Value = (object)paciente.Sexo ?? "";
                cmd.Parameters.Add("@Direccion", SqlDbType.NVarChar, 200).Value = (object)paciente.Direccion ?? "";
                cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20).Value = (object)paciente.Telefono ?? "";
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (object)paciente.Email ?? "";
                cmd.Parameters.Add("@Ocupacion", SqlDbType.NVarChar, 100).Value = (object)paciente.Ocupacion ?? "";
                cmd.Parameters.Add("@ContactoEmergencia", SqlDbType.NVarChar, 100).Value = (object)paciente.ContactoEmergencia ?? "";
                cmd.Parameters.Add("@TelefonoEmergencia", SqlDbType.NVarChar, 20).Value = (object)paciente.TelefonoEmergencia ?? "";
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = paciente.Activo;

                await conn.OpenAsync();
                object resultado = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(resultado) > 0;
            }
        }

        // ============================================
        // 6. CAMBIAR ESTADO (ALTA/BAJA LÓGICA):
        //    sp_cambiarEstado_pacientes
        // ============================================
        public async Task<bool> CambiarEstadoPaciente(int id, bool activo)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_cambiarEstado_pacientes", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;

                await conn.OpenAsync();
                object resultado = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(resultado) > 0;
            }
        }
    }
}
