using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repository
{
    public class TratamientoRepository
    {
        private readonly string _connectionString;

        public TratamientoRepository(IConfiguration configuracion)
        {
            _connectionString = configuracion.GetConnectionString("DefaultConnection");
        }

        public async Task<(List<Tratamiento> tratamientos, int totalRegistros)> ObtenerTratamientosPaginadosSP(int page, int pageSize)
        {
            var lista = new List<Tratamiento>();
            var sql = "dbo.sp_listar_tratamiento_paginados";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var tratamiento = new Tratamiento
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                            CategoriaTratamientoId = reader.GetInt32(3),
                            Precio = reader.GetDecimal(5),
                            DuracionMinutos = reader.GetInt32(6),
                            Activo = reader.GetBoolean(7)
                        };

                        if (!reader.IsDBNull(4))
                        {
                            tratamiento.CategoriaTratamiento = new CategoriaTratamiento
                            {
                                Id = tratamiento.CategoriaTratamientoId,
                                Nombre = reader.GetString(4)
                            };
                        }

                        lista.Add(tratamiento);
                    }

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
        // Funciona para insertar una categoria con sp
        public async Task AgregarTratamientoSP(Tratamiento tratamiento)
        {
            var sql = "dbo.sp_agregar_tratamiento";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", tratamiento.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", tratamiento.Descripcion);
                cmd.Parameters.AddWithValue("@CategoriaTratamientoId", tratamiento.CategoriaTratamientoId);
                cmd.Parameters.AddWithValue("@Precio", tratamiento.Precio);
                cmd.Parameters.AddWithValue("@DuracionMinutos", tratamiento.DuracionMinutos);
                cmd.Parameters.AddWithValue("@Activo", tratamiento.Activo);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // Funciona para obtener una tratamiento con SP
        public async Task<Tratamiento> ObtenerPorIdTratamientoSP(int id)
        {
            var sql = "dbo.sp_obtener_id_tratamiento";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Tratamiento
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"].ToString(),
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            DuracionMinutos = Convert.ToInt32(reader["DuracionMinutos"]),
                            Activo = Convert.ToBoolean(reader["Activo"]),
                            CategoriaTratamientoId = Convert.ToInt32(reader["CategoriaTratamientoId"])
                        };
                    }
                }

            }
            return null;
        }

        // Funciona para editar una tratamiento con sp
        public async Task EditarTratamientoSP(Tratamiento tratamiento)
        {
            var sql = "dbo.sp_editar_tratamiento";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", tratamiento.Id);
                cmd.Parameters.AddWithValue("@Nombre", tratamiento.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", tratamiento.Descripcion);
                cmd.Parameters.AddWithValue("@CategoriaTratamientoId", tratamiento.CategoriaTratamientoId);
                cmd.Parameters.AddWithValue("@Precio", tratamiento.Precio);
                cmd.Parameters.AddWithValue("@DuracionMinutos", tratamiento.DuracionMinutos);
                cmd.Parameters.AddWithValue("@Activo", tratamiento.Activo);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // Funciona para eliminar una categoria con sp
        public async Task EliminarTratamientoSP(int id)
        {
            var sql = "dbo.sp_eliminar_tratamiento";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                await conn.OpenAsync();
                await cmd.ExecuteReaderAsync();
            }
        }

        public async Task<EstadisticasTratamiento> ObtenerEstadisticasTratamientoSP()
        {
            var estadisticas = new EstadisticasTratamiento();
            var sql = "dbo.sp_obtener_estadisticas_tratamiento";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        estadisticas.TotalTratamientos = Convert.ToInt32(reader["TotalTratamientos"]);
                        estadisticas.TratamientosActivos = Convert.ToInt32(reader["TratamientosActivos"]);
                        estadisticas.TratamientosInactivos = Convert.ToInt32(reader["TratamientosInactivos"]);
                        estadisticas.PrecioPromedio = Convert.ToDecimal(reader["PrecioPromedio"]);
                        estadisticas.DuracionPromedio = Convert.ToDecimal(reader["DuracionPromedio"]);
                        estadisticas.TratamientoMasCostosoNombre = reader["TratamientoMasCostosoNombre"] == DBNull.Value ? null
                            : reader["TratamientoMasCostosoNombre"].ToString();
                        estadisticas.TratamientoMasCostosoPrecio = reader["TratamientoMasCostosoPrecio"] == DBNull.Value ? null
                            : Convert.ToDecimal(reader["TratamientoMasCostosoPrecio"]);
                    }
                }
            }

            return estadisticas;
        }

    }
}
