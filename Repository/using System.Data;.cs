using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class DetalleHistoriaRepository
    {
        private readonly string _connectionString;

        public DetalleHistoriaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR POR HISTORIA ----------
        public List<DetalleHistoria> ListarPorHistoria(int historiaId)
        {
            var lista = new List<DetalleHistoria>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_detalle_historia_por_historia", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@HistoriaClinicaId", historiaId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapDetalle(reader));

            return lista;
        }

        // ---------- OBTENER POR ID ----------
        public DetalleHistoria? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_detalle_historia", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapDetalle(reader) : null;
        }

        // ---------- AGREGAR ----------
        public int Agregar(DetalleHistoria d)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_detalle_historia", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@HistoriaClinicaId", d.HistoriaClinicaId);
            cmd.Parameters.AddWithValue("@Procedimiento", d.Procedimiento);
            cmd.Parameters.AddWithValue("@PiezaDental", (object?)d.PiezaDental ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observacion", (object?)d.Observacion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Precio", d.Precio);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ---------- EDITAR ----------
        public void Editar(DetalleHistoria d)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_detalle_historia", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", d.Id);
            cmd.Parameters.AddWithValue("@Procedimiento", d.Procedimiento);
            cmd.Parameters.AddWithValue("@PiezaDental", (object?)d.PiezaDental ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observacion", (object?)d.Observacion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Precio", d.Precio);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ELIMINAR ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_detalle_historia", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- MAPEO ----------
        private static DetalleHistoria MapDetalle(SqlDataReader r) => new DetalleHistoria
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            HistoriaClinicaId = r.GetInt32(r.GetOrdinal("HistoriaClinicaId")),
            Procedimiento = r.GetString(r.GetOrdinal("Procedimiento")),
            PiezaDental = r.GetString(r.GetOrdinal("PiezaDental")),
            Observacion = r.GetString(r.GetOrdinal("Observacion")),
            Precio = r.GetDecimal(r.GetOrdinal("Precio"))
        };
    }
}