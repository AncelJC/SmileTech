
using Microsoft.Data.SqlClient;
using SmileTech.Models;
using System.Data;

namespace SmileTech.Repository
{
    public class OdontologoRepository
    {
        private readonly string _connectionString;

        public OdontologoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión DefaultConnection.");
        }

        // ============================================
        // 1. LISTAR ODONTOLOGOS CON PAGINACION Y FILTROS
        // ============================================

        public async Task<(List<Odontologo> odontologo, int totalRegistros)>
            ObtenerOdontologoPaginadosSP(
                int page,
                int pageSize,
                bool? soloActivos = null,
                int? especialidadId = null,
                string buscar = null)
        {
            var lista = new List<Odontologo>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "sp_listarPaginados_odontologos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@page", SqlDbType.Int).Value = page;
                cmd.Parameters.Add("@pageSize", SqlDbType.Int).Value = pageSize;

                cmd.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value =
                    (object)soloActivos ?? DBNull.Value;

                cmd.Parameters.Add("@EspecialidadId", SqlDbType.Int).Value =
                    (object)especialidadId ?? DBNull.Value;

                cmd.Parameters.Add("@Buscar", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(buscar)
                        ? DBNull.Value
                        : buscar.Trim();

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new Odontologo
                        {
                            Id = reader.GetInt32(0),
                            Nombres = reader.GetString(1),
                            Apellidos = reader.GetString(2),
                            DocumentoIdentidad = reader.GetString(3),
                            NumeroColegiatura = reader.GetString(4),
                            Telefono = reader.GetString(5),
                            Email = reader.GetString(6),
                            EspecialidadId = reader.GetInt32(7),

                            Especialidad = new Especialidad
                            {
                                Nombre = reader.GetString(8)
                            },

                            Activo = reader.GetBoolean(9),
                            FechaRegistro = reader.GetDateTime(10)
                        });
                    }

                    int total = 0;

                    if (await reader.NextResultAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            total = reader.GetInt32(0);
                        }
                    }

                    return (lista, total);
                }
            }
        }

        // ============================================
        // 2. OBTENER ODONTOLOGO POR ID
        // ============================================

        public async Task<Odontologo> ObtenerPorId(int id)
        {
            Odontologo odontologo = null;

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "sp_obtenerPorId_odontologos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        odontologo = new Odontologo
                        {
                            Id = reader.GetInt32(0),
                            Nombres = reader.GetString(1),
                            Apellidos = reader.GetString(2),
                            DocumentoIdentidad = reader.GetString(3),
                            NumeroColegiatura = reader.GetString(4),
                            Telefono = reader.GetString(5),
                            Email = reader.GetString(6),
                            EspecialidadId = reader.GetInt32(7),

                            Especialidad = new Especialidad
                            {
                                Nombre = reader.GetString(8)
                            },

                            Activo = reader.GetBoolean(9),
                            FechaRegistro = reader.GetDateTime(10)
                        };
                    }
                }
            }

            return odontologo;
        }

        // ============================================
        // 3. REGISTRAR ODONTOLOGO
        // ============================================

        public async Task<int> Registrar(Odontologo odontologo)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "sp_insertar_odontologos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100)
                    .Value = odontologo.Nombres;

                cmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100)
                    .Value = odontologo.Apellidos;

                cmd.Parameters.Add("@DocumentoIdentidad", SqlDbType.NVarChar, 20)
                    .Value = odontologo.DocumentoIdentidad;

                cmd.Parameters.Add("@NumeroColegiatura", SqlDbType.NVarChar, 50)
                    .Value = odontologo.NumeroColegiatura;

                cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20)
                    .Value = odontologo.Telefono;

                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150)
                    .Value = odontologo.Email;

                cmd.Parameters.Add("@EspecialidadId", SqlDbType.Int)
                    .Value = odontologo.EspecialidadId;

                cmd.Parameters.Add("@Activo", SqlDbType.Bit)
                    .Value = odontologo.Activo;

                await conn.OpenAsync();

                object resultado = await cmd.ExecuteScalarAsync();

                return Convert.ToInt32(resultado);
            }
        }

        // ============================================
        // 4. ACTUALIZAR ODONTOLOGO
        // ============================================

        public async Task<bool> Actualizar(Odontologo odontologo)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "sp_actualizar_odontologos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int)
                    .Value = odontologo.Id;

                cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100)
                    .Value = odontologo.Nombres;

                cmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100)
                    .Value = odontologo.Apellidos;

                cmd.Parameters.Add("@DocumentoIdentidad", SqlDbType.NVarChar, 20)
                    .Value = odontologo.DocumentoIdentidad;

                cmd.Parameters.Add("@NumeroColegiatura", SqlDbType.NVarChar, 50)
                    .Value = odontologo.NumeroColegiatura;

                cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20)
                    .Value = odontologo.Telefono;

                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150)
                    .Value = odontologo.Email;

                cmd.Parameters.Add("@EspecialidadId", SqlDbType.Int)
                    .Value = odontologo.EspecialidadId;

                cmd.Parameters.Add("@Activo", SqlDbType.Bit)
                    .Value = odontologo.Activo;

                await conn.OpenAsync();

                object resultado = await cmd.ExecuteScalarAsync();

                return Convert.ToInt32(resultado) > 0;
            }
        }

        // ============================================
        // 5. DESACTIVAR ODONTOLOGO
        // ============================================

        public async Task<bool> Desactivar(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "sp_cambiarEstado_odontologos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = false;

                await conn.OpenAsync();

                object resultado = await cmd.ExecuteScalarAsync();

                return Convert.ToInt32(resultado) > 0;
            }
        }
    }
}
