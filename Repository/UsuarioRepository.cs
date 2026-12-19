using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class UsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR PAGINADOS ----------
        public (List<Usuario> Items, int TotalRegistros) ListarPaginados(int page = 1, int pageSize = 5)
        {
            var lista = new List<Usuario>();
            int total = 0;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_usuario_paginados", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@page", page);
            cmd.Parameters.AddWithValue("@pageSize", pageSize);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                lista.Add(MapUsuarioBasico(reader));   // ← sin PasswordHash

            if (reader.NextResult() && reader.Read())
                total = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

            return (lista, total);
        }

        // ---------- OBTENER POR ID ----------
        public Usuario? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_id_usuario", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapUsuarioCompleto(reader) : null;
        }

        // ---------- OBTENER POR USERNAME (login) ----------
        public Usuario? ObtenerPorUsername(string username)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_usuario_por_username", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@NombreUsuario", username);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapUsuarioCompleto(reader) : null;
        }

        // ---------- MAPEO BÁSICO (listados, sin PasswordHash) ----------
        private static Usuario MapUsuarioBasico(SqlDataReader r) => new Usuario
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            NombreUsuario = r.GetString(r.GetOrdinal("NombreUsuario")),
            Nombres = r.GetString(r.GetOrdinal("Nombres")),
            Apellidos = r.GetString(r.GetOrdinal("Apellidos")),
            Email = r.GetString(r.GetOrdinal("Email")),
            Telefono = r.GetString(r.GetOrdinal("Telefono")),
            Activo = r.GetBoolean(r.GetOrdinal("Activo")),
            FechaCreacion = r.GetDateTime(r.GetOrdinal("FechaCreacion")),
            UltimoAcceso = r.IsDBNull(r.GetOrdinal("UltimoAcceso"))
                                ? null
                                : r.GetDateTime(r.GetOrdinal("UltimoAcceso"))
        };

        // ---------- MAPEO COMPLETO (incluye PasswordHash) ----------
        private static Usuario MapUsuarioCompleto(SqlDataReader r)
        {
            var u = MapUsuarioBasico(r);
            u.PasswordHash = r.GetString(r.GetOrdinal("PasswordHash"));
            return u;
        }

        // ---------- AGREGAR ----------
        public int Agregar(Usuario u)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_usuario", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
            cmd.Parameters.AddWithValue("@Nombres", u.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", u.Apellidos);
            cmd.Parameters.AddWithValue("@Email", u.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", u.PasswordHash);
            cmd.Parameters.AddWithValue("@Telefono", (object?)u.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Activo", u.Activo);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ---------- EDITAR ----------
        public void Editar(Usuario u)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_usuario", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", u.Id);
            cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
            cmd.Parameters.AddWithValue("@Nombres", u.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", u.Apellidos);
            cmd.Parameters.AddWithValue("@Email", u.Email);
            cmd.Parameters.AddWithValue("@Telefono", (object?)u.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Activo", u.Activo);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- CAMBIAR PASSWORD ----------
        public void CambiarPassword(int id, string passwordHash)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_cambiar_password", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ACTUALIZAR ÚLTIMO ACCESO ----------
        public void ActualizarUltimoAcceso(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_actualizar_ultimo_acceso", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ELIMINAR ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_usuario", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ROLES ----------
        public List<Rol> ObtenerRolesDeUsuario(int usuarioId)
        {
            var roles = new List<Rol>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_roles_de_usuario", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                roles.Add(new Rol
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre"))
                });
            }
            return roles;
        }

        public void AsignarRoles(int usuarioId, IEnumerable<int> rolIds)
        {
            var csv = string.Join(",", rolIds);

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_asignar_roles_usuario", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@RolIds", csv);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}