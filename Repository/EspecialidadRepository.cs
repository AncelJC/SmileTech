using Microsoft.Data.SqlClient;
using System.Data;
using SmileTech.Models;

namespace SmileTech.Repository
{
    public class EspecialidadRepository
    {
        private readonly string _connectionString;

        public EspecialidadRepository(IConfiguration configuracion)
        {
            _connectionString = configuracion.GetConnectionString("DefaultConnection");
        }


        public async Task <(List<Especialidad> especialidad, int totalRegistros)> ObtenerEspecilaidadPaginadosSP(int page, int pageSize)
        {
            var lista = new List<Especialidad>();
            var sql = "sp_listar_especialdad_paginados"; // Nombre del procedimiento almacenado
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure; // Indicar que es un procedimiento almacenado
                cmd.Parameters.AddWithValue("@Page", page);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);
                await conn.OpenAsync();
                using(var reader = await cmd.ExecuteReaderAsync())           
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new Especialidad
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Descripcion = reader.GetString(2),
                            Activo = reader.GetBoolean(3)
                        });
                    }
                    await reader.NextResultAsync(); // Mover al siguiente conjunto de resultados
                    int total = 0;
                    if (await reader.ReadAsync())
                    {
                        total = reader.GetInt32(0);
                    }
                    return (lista, total);
                }

            }
            
        }

        public Especialidad ObtenerPorId(int id)
        {
            Especialidad especialidad = null;
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_obtenerPorId_especialdad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    especialidad = new Especialidad
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Nombre = dr["Nombre"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Activo = Convert.ToBoolean(dr["Activo"])
                    };
                }
            }
            return especialidad;
        }

        public void Agregar(Especialidad especialidad)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_agregar_especialdad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", especialidad.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", especialidad.Descripcion);
                cmd.Parameters.AddWithValue("@Activo", especialidad.Activo);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Editar(Especialidad especialidad)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_especialdad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", especialidad.Id);
                cmd.Parameters.AddWithValue("@Nombre", especialidad.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", especialidad.Descripcion);
                cmd.Parameters.AddWithValue("@Activo", especialidad.Activo);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_especialdad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
