using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class MaterialRepository
    {
        private readonly string _connectionString;

        public MaterialRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR PAGINADOS ----------
        public (List<Material> Items, int TotalRegistros) ListarPaginados(int page = 1, int pageSize = 5)
        {
            var lista = new List<Material>();
            int total = 0;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_material_paginados", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@page", page);
            cmd.Parameters.AddWithValue("@pageSize", pageSize);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Material
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    UnidadMedida = reader.GetString(reader.GetOrdinal("UnidadMedida")),
                    StockActual = reader.GetInt32(reader.GetOrdinal("StockActual")),
                    StockMinimo = reader.GetInt32(reader.GetOrdinal("StockMinimo")),
                    PrecioCompra = reader.GetDecimal(reader.GetOrdinal("PrecioCompra")),
                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
                });
            }

            if (reader.NextResult() && reader.Read())
                total = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

            return (lista, total);
        }

        // ---------- OBTENER POR ID ----------
        public Material? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_id_material", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new Material
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                UnidadMedida = reader.GetString(reader.GetOrdinal("UnidadMedida")),
                StockActual = reader.GetInt32(reader.GetOrdinal("StockActual")),
                StockMinimo = reader.GetInt32(reader.GetOrdinal("StockMinimo")),
                PrecioCompra = reader.GetDecimal(reader.GetOrdinal("PrecioCompra")),
                Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
            };
        }

        // ---------- AGREGAR ----------
        public int Agregar(Material material)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_material", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Nombre", material.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)material.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UnidadMedida", (object?)material.UnidadMedida ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StockActual", material.StockActual);
            cmd.Parameters.AddWithValue("@StockMinimo", material.StockMinimo);
            cmd.Parameters.AddWithValue("@PrecioCompra", material.PrecioCompra);
            cmd.Parameters.AddWithValue("@Activo", material.Activo);

            conn.Open();
            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        // ---------- EDITAR ----------
        public void Editar(Material material)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_material", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", material.Id);
            cmd.Parameters.AddWithValue("@Nombre", material.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)material.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UnidadMedida", (object?)material.UnidadMedida ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StockActual", material.StockActual);
            cmd.Parameters.AddWithValue("@StockMinimo", material.StockMinimo);
            cmd.Parameters.AddWithValue("@PrecioCompra", material.PrecioCompra);
            cmd.Parameters.AddWithValue("@Activo", material.Activo);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ELIMINAR ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_material", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}