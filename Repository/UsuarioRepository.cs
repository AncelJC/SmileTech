using Microsoft.Data.SqlClient;
using SmileTech.Models;
using System.Data;

namespace SmileTech.Repository
{
    public class UsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // 1. Validar Login con SP: sp_login_usuario
        public async Task<(Usuario? usuario, string rol)> ValidarLoginSP(string nombreUsuario, string password)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_login_usuario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario ?? "");
                cmd.Parameters.AddWithValue("@PasswordHash", password ?? "");

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        var usuario = new Usuario
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            NombreUsuario = reader["NombreUsuario"].ToString(),
                            Nombres = reader["Nombres"].ToString(),
                            Apellidos = reader["Apellidos"].ToString()
                        };
                        string rol = reader["Rol"].ToString() ?? "SinRol";
                        return (usuario, rol);
                    }
                }
            }
            return (null, "");
        }

        // 2. Listar Usuarios con SP: sp_listar_usuarios
        public async Task<List<Usuario>> ObtenerUsuariosSP()
        {
            var lista = new List<Usuario>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_listar_usuarios", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var u = new Usuario
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            NombreUsuario = reader["NombreUsuario"].ToString(),
                            Nombres = reader["Nombres"].ToString(),
                            Apellidos = reader["Apellidos"].ToString(),
                            Email = reader["Email"].ToString(),
                            PasswordHash = reader["PasswordHash"].ToString(),
                            Telefono = reader["Telefono"].ToString(),
                            Activo = Convert.ToBoolean(reader["Activo"]),
                            FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                            UltimoAcceso = reader["UltimoAcceso"] == DBNull.Value ? null : Convert.ToDateTime(reader["UltimoAcceso"])
                        };

                        if (reader["RolNombre"] != DBNull.Value)
                        {
                            u.UsuarioRoles.Add(new UsuarioRol
                            {
                                RolId = Convert.ToInt32(reader["RolId"]),
                                Rol = new Rol
                                {
                                    Id = Convert.ToInt32(reader["RolId"]),
                                    Nombre = reader["RolNombre"].ToString()
                                }
                            });
                        }
                        lista.Add(u);
                    }
                }
            }
            return lista;
        }

        // 3. Crear Usuario con SP: sp_crear_usuario
        public async Task CrearUsuarioSP(Usuario usuario, int rolId)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_crear_usuario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
                cmd.Parameters.AddWithValue("@Nombres", usuario.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
                cmd.Parameters.AddWithValue("@Email", usuario.Email);
                cmd.Parameters.AddWithValue("@PasswordHash", usuario.PasswordHash);
                cmd.Parameters.AddWithValue("@Telefono", (object?)usuario.Telefono ?? "");
                cmd.Parameters.AddWithValue("@RolId", rolId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // 4. Editar Usuario con SP: sp_editar_usuario
        public async Task EditarUsuarioSP(Usuario usuario, int rolId)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_editar_usuario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", usuario.Id);
                cmd.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
                cmd.Parameters.AddWithValue("@Nombres", usuario.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
                cmd.Parameters.AddWithValue("@Email", usuario.Email);
                cmd.Parameters.AddWithValue("@PasswordHash", usuario.PasswordHash);
                cmd.Parameters.AddWithValue("@Telefono", (object?)usuario.Telefono ?? "");
                cmd.Parameters.AddWithValue("@Activo", usuario.Activo);
                cmd.Parameters.AddWithValue("@RolId", rolId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // 5. Eliminar Usuario con SP: sp_eliminar_usuario
        public async Task EliminarUsuarioSP(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_eliminar_usuario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // 6. Obtener lista de Roles activos (para los desplegables <select>)
        public async Task<List<Rol>> ObtenerRolesActivosAsync()
        {
            var roles = new List<Rol>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT Id, Nombre FROM Roles WHERE Activo = 1", conn))
            {
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        roles.Add(new Rol
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1)
                        });
                    }
                }
            }
            return roles;
        }
    }
}

