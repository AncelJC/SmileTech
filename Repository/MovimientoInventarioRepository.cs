using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class MovimientoInventarioRepository
    {
        private readonly string _connectionString;

        public MovimientoInventarioRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR PAGINADOS (opcionalmente filtrado por material) ----------
        public (List<MovimientoInventario> Items, int TotalRegistros) ListarPaginados(
            int page = 1, int pageSize = 5, int? materialId = null)
        {
            var lista = new List<MovimientoInventario>();
            int total = 0;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_movimiento_paginados", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@page", page);
            cmd.Parameters.AddWithValue("@pageSize", pageSize);
            cmd.Parameters.AddWithValue("@MaterialId", (object?)materialId ?? DBNull.Value);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new MovimientoInventario
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    MaterialId = reader.GetInt32(reader.GetOrdinal("MaterialId")),
                    Tipo = reader.GetString(reader.GetOrdinal("Tipo")),
                    Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad")),
                    Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                    Motivo = reader.GetString(reader.GetOrdinal("Motivo")),
                    UsuarioResponsable = reader.GetString(reader.GetOrdinal("UsuarioResponsable")),
                    Material = new Material
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("MaterialId")),
                        Nombre = reader.GetString(reader.GetOrdinal("MaterialNombre"))
                    }
                });
            }

            if (reader.NextResult() && reader.Read())
                total = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

            return (lista, total);
        }

        // ---------- OBTENER POR ID ----------
        public MovimientoInventario? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_id_movimiento", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new MovimientoInventario
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                MaterialId = reader.GetInt32(reader.GetOrdinal("MaterialId")),
                Tipo = reader.GetString(reader.GetOrdinal("Tipo")),
                Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad")),
                Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                Motivo = reader.GetString(reader.GetOrdinal("Motivo")),
                UsuarioResponsable = reader.GetString(reader.GetOrdinal("UsuarioResponsable")),
                Material = new Material
                {
                    Id = reader.GetInt32(reader.GetOrdinal("MaterialId")),
                    Nombre = reader.GetString(reader.GetOrdinal("MaterialNombre"))
                }
            };
        }

        // ---------- AGREGAR (actualiza stock vía SP) ----------
        public int Agregar(MovimientoInventario movimiento)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_movimiento", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@MaterialId", movimiento.MaterialId);
            cmd.Parameters.AddWithValue("@Tipo", movimiento.Tipo);
            cmd.Parameters.AddWithValue("@Cantidad", movimiento.Cantidad);
            cmd.Parameters.AddWithValue("@Motivo", movimiento.Motivo);
            cmd.Parameters.AddWithValue("@UsuarioResponsable", movimiento.UsuarioResponsable);

            conn.Open();
            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        // ---------- ELIMINAR (revierte stock vía SP) ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_movimiento", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- LISTA SIMPLE DE MATERIALES ACTIVOS (para combo) ----------
        public List<Material> ListarMaterialesActivos()
        {
            var lista = new List<Material>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_materiales_activos", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Material
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    UnidadMedida = reader.GetString(reader.GetOrdinal("UnidadMedida")),
                    StockActual = reader.GetInt32(reader.GetOrdinal("StockActual"))
                });
            }
            return lista;
        }
    }
}