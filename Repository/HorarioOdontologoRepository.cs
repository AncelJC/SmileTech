using Microsoft.Data.SqlClient;
using SmileTech.Models;
using System.Data;

namespace SmileTech.Repository
{
    public class HorarioOdontologoRepository
    {
        private readonly string _connectionString;

        public HorarioOdontologoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión DefaultConnection.");
        }

        // LISTAR HORARIOS
        public async Task<List<HorarioOdontologo>> Listar()
        {
            var lista = new List<HorarioOdontologo>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_listar_horarios_odontologo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new HorarioOdontologo
                        {
                            Id = reader.GetInt32(0),

                            OdontologoId = reader.GetInt32(1),

                            Odontologo = new Odontologo
                            {
                                Nombres = reader.GetString(2),
                                Apellidos = reader.GetString(3)
                            },

                            DiaSemana = (DayOfWeek)reader.GetInt32(4),

                            HoraInicio = reader.GetTimeSpan(5),

                            HoraFin = reader.GetTimeSpan(6),

                            Activo = reader.GetBoolean(7)
                        });
                    }
                }
            }

            return lista;
        }

        // OBTENER HORARIO POR ID
        public async Task<HorarioOdontologo?> ObtenerPorId(int id)
        {
            HorarioOdontologo? horario = null;

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "sp_obtenerPorId_horario_odontologo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        horario = new HorarioOdontologo
                        {
                            Id = reader.GetInt32(0),

                            OdontologoId = reader.GetInt32(1),

                            Odontologo = new Odontologo
                            {
                                Nombres = reader.GetString(2),
                                Apellidos = reader.GetString(3)
                            },

                            DiaSemana = (DayOfWeek)reader.GetInt32(4),

                            HoraInicio = reader.GetTimeSpan(5),

                            HoraFin = reader.GetTimeSpan(6),

                            Activo = reader.GetBoolean(7)
                        };
                    }
                }
            }

            return horario;
        }

        // REGISTRAR HORARIO
        public async Task<int> Registrar(HorarioOdontologo horario)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "sp_registrar_horario_odontologo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@OdontologoId", SqlDbType.Int)
                    .Value = horario.OdontologoId;

                cmd.Parameters.Add("@DiaSemana", SqlDbType.Int)
                    .Value = (int)horario.DiaSemana;

                cmd.Parameters.Add("@HoraInicio", SqlDbType.Time)
                    .Value = horario.HoraInicio;

                cmd.Parameters.Add("@HoraFin", SqlDbType.Time)
                    .Value = horario.HoraFin;

                await conn.OpenAsync();

                object? resultado = await cmd.ExecuteScalarAsync();

                return Convert.ToInt32(resultado);
            }
        }

        // ACTUALIZAR HORARIO
        public async Task<bool> Actualizar(HorarioOdontologo horario)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "sp_actualizar_horario_odontologo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int)
                    .Value = horario.Id;

                cmd.Parameters.Add("@OdontologoId", SqlDbType.Int)
                    .Value = horario.OdontologoId;

                cmd.Parameters.Add("@DiaSemana", SqlDbType.Int)
                    .Value = (int)horario.DiaSemana;

                cmd.Parameters.Add("@HoraInicio", SqlDbType.Time)
                    .Value = horario.HoraInicio;

                cmd.Parameters.Add("@HoraFin", SqlDbType.Time)
                    .Value = horario.HoraFin;

                await conn.OpenAsync();

                object? resultado = await cmd.ExecuteScalarAsync();

                return resultado != null &&
                       resultado != DBNull.Value &&
                       Convert.ToInt32(resultado) > 0;
            }
        }

        // DESACTIVAR HORARIO
        public async Task<bool> Desactivar(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "sp_desactivar_horario_odontologo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                await conn.OpenAsync();

                object? resultado = await cmd.ExecuteScalarAsync();

                return resultado != null &&
                       resultado != DBNull.Value &&
                       Convert.ToInt32(resultado) > 0;
            }
        }
    }
}