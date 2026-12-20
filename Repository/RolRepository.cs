using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class RolRepository
    {
        private readonly string _connectionString;

        public RolRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR PAGINADOS ----------
        public (List<Rol> Items, int TotalRegistros) ListarPaginados(int page = 1, int pageSize = 5)
        {
            var lista = new List<Rol>();
            int total = 0;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_rol_paginados", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@page", page);
            cmd.Parameters.AddWithValue("@pageSize", pageSize);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Rol
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
                });
            }

            if (reader.NextResult() && reader.Read())
                total = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

            return (lista, total);
        }

        // ---------- OBTENER POR ID ----------
        public Rol? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_id_rol", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new Rol
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
            };
        }

        // ---------- AGREGAR ----------
        public int Agregar(Rol rol)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_rol", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)rol.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Activo", rol.Activo);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ---------- EDITAR ----------
        public void Editar(Rol rol)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_rol", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", rol.Id);
            cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)rol.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Activo", rol.Activo);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ELIMINAR ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_rol", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- LISTAR ACTIVOS (para combos) ----------
        public List<Rol> ListarActivos()
        {
            var lista = new List<Rol>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_rol_activos", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Rol
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Activo = true
                });
            }
            return lista;
        }
    }
}