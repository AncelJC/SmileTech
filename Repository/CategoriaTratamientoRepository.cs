using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repository
{
    public class CategoriaTratamientoRepository
    {
        private readonly string _connectionString;

        public CategoriaTratamientoRepository(IConfiguration configuracion)
        {
            _connectionString = configuracion.GetConnectionString("DefaultConnection");
        }

        // Función para listar los productos paginados con procedimiento almacenado
        public async Task<(List<CategoriaTratamiento> categoriaTratamientos, int totalRegistros)> ObtenerCategoriaTratamientosPaginadosSP(int page, int pageSize)
        {
            var lista = new List<CategoriaTratamiento>();
            var sql = "dbo.sp_listar_categoriaTratamiento_paginados";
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
                        lista.Add(new CategoriaTratamiento
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Descripcion = reader.GetString(2),
                            Activo = reader.GetBoolean(3),
                        });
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
        public async Task AgregarCategoriaTratamientoSP(CategoriaTratamiento categoriaTratamiento)
        {
            var sql = "dbo.sp_agregar_categoriaTratamiento";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", categoriaTratamiento.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", categoriaTratamiento.Descripcion);
                cmd.Parameters.AddWithValue("@Activo", categoriaTratamiento.Activo);
                await conn.OpenAsync();
                await cmd.ExecuteReaderAsync();
            }
        }

        // Funciona para obtener una categoria con sp
        public async Task<CategoriaTratamiento> ObtenerPorIdCategoriaTratamientoSP(int id)
        {
            var sql = "dbo.sp_obtener_id_categoriaTratamiento";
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
                        return new CategoriaTratamiento
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"].ToString(),
                            Activo = Convert.ToBoolean(reader["Activo"])
                        };
                    }
                }

            }
            return null;
        }

        // Funciona para eliminar una categoria con sp
        public async Task EditarCategoriaTratamientoSP(CategoriaTratamiento categoriaTratamiento)
        {
            var sql = "dbo.sp_editar_categoriaTratamiento";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", categoriaTratamiento.Id);
                cmd.Parameters.AddWithValue("@Nombre", categoriaTratamiento.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", categoriaTratamiento.Descripcion);
                cmd.Parameters.AddWithValue("@Activo", categoriaTratamiento.Activo);
                await conn.OpenAsync();
                await cmd.ExecuteReaderAsync();
            }
        }

        // Funciona para eliminar una categoria con sp
        public async Task EliminarCategoriaTratamientoSP(int id)
        {
            var sql = "dbo.sp_eliminar_categoriaTratamiento";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                await conn.OpenAsync();
                await cmd.ExecuteReaderAsync();
            }
        }

        // Funciona para listar todas las categorias con SP
        public async Task<List<CategoriaTratamiento>> ListarCategoriaTratamientoSP()
        {
            var lista = new List<CategoriaTratamiento>();

            var sql = "dbo.sp_listar_categoriatratamiento";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new CategoriaTratamiento
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"].ToString(),
                            Activo = Convert.ToBoolean(reader["Activo"])
                        });
                    }
                }
            }

            return lista;
        }


        public async Task<EstadisticasCategoriaTratamiento> ObtenerEstadisticasCategoriaTratamientoSP()
        {
            var estadisticas = new EstadisticasCategoriaTratamiento();

            var sql = "dbo.sp_obtener_estadisticas_categoriaTratamiento";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        estadisticas.TotalCategorias = Convert.ToInt32(reader["TotalCategorias"]);
                        estadisticas.CategoriasActivas = Convert.ToInt32(reader["CategoriasActivas"]);
                        estadisticas.CategoriasInactivas = Convert.ToInt32(reader["CategoriasInactivas"]);
                        estadisticas.TotalTratamientos = Convert.ToInt32(reader["TotalTratamientos"]);
                        estadisticas.TratamientosActivos = Convert.ToInt32(reader["TratamientosActivos"]);
                        estadisticas.TratamientosInactivos = Convert.ToInt32(reader["TratamientosInactivos"]);
                        estadisticas.CategoriasSinTratamientos = Convert.ToInt32(reader["CategoriasSinTratamientos"]);
                    }
                }
            }

            return estadisticas;
        }

    }
}
