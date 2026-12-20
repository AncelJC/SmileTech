using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class PiezaDentalRepository
    {
        private readonly string _connectionString;

        public PiezaDentalRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<PiezaDental> ListarPorOdontograma(int odontogramaId)
        {
            var lista = new List<PiezaDental>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_piezas_por_odontograma", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@OdontogramaId", odontogramaId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapPieza(reader));

            return lista;
        }

        public PiezaDental? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_pieza_dental", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapPieza(reader) : null;
        }

        public int Agregar(PiezaDental p)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_pieza_dental", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@OdontogramaId", p.OdontogramaId);
            cmd.Parameters.AddWithValue("@NumeroPieza", p.NumeroPieza);
            cmd.Parameters.AddWithValue("@Estado", p.Estado);
            cmd.Parameters.AddWithValue("@Superficies", (object?)p.Superficies ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)p.Observaciones ?? DBNull.Value);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Editar(PiezaDental p)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_pieza_dental", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", p.Id);
            cmd.Parameters.AddWithValue("@NumeroPieza", p.NumeroPieza);
            cmd.Parameters.AddWithValue("@Estado", p.Estado);
            cmd.Parameters.AddWithValue("@Superficies", (object?)p.Superficies ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)p.Observaciones ?? DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_pieza_dental", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        private static PiezaDental MapPieza(SqlDataReader r) => new PiezaDental
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            OdontogramaId = r.GetInt32(r.GetOrdinal("OdontogramaId")),
            NumeroPieza = r.GetString(r.GetOrdinal("NumeroPieza")),
            Estado = r.GetString(r.GetOrdinal("Estado")),
            Superficies = r.GetString(r.GetOrdinal("Superficies")),
            Observaciones = r.GetString(r.GetOrdinal("Observaciones"))
        };
    }
}