using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class AntecedenteMedicoRepository
    {
        private readonly string _connectionString;

        public AntecedenteMedicoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- OBTENER POR PACIENTE ----------
        public AntecedenteMedico? ObtenerPorPaciente(int pacienteId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_antecedente_por_paciente", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PacienteId", pacienteId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapAntecedente(reader) : null;
        }

        // ---------- OBTENER POR ID ----------
        public AntecedenteMedico? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_id_antecedente", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapAntecedente(reader) : null;
        }

        // ---------- AGREGAR ----------
        public int Agregar(AntecedenteMedico a)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_antecedente", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            AgregarParametros(cmd, a, incluirId: false);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ---------- EDITAR ----------
        public void Editar(AntecedenteMedico a)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_antecedente", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            AgregarParametros(cmd, a, incluirId: true);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ELIMINAR ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_antecedente", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- UPSERT POR PACIENTE ----------
        public int GuardarPorPaciente(AntecedenteMedico a)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_guardar_antecedente_por_paciente", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            AgregarParametros(cmd, a, incluirId: false, incluirPacienteId: true);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ---------- HELPERS ----------
        private static void AgregarParametros(SqlCommand cmd, AntecedenteMedico a,
            bool incluirId, bool incluirPacienteId = true)
        {
            if (incluirId)
                cmd.Parameters.AddWithValue("@Id", a.Id);

            if (incluirPacienteId)
                cmd.Parameters.AddWithValue("@PacienteId", a.PacienteId);

            cmd.Parameters.AddWithValue("@Alergias", a.Alergias);
            cmd.Parameters.AddWithValue("@DetalleAlergias", (object?)a.DetalleAlergias ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Diabetes", a.Diabetes);
            cmd.Parameters.AddWithValue("@Hipertension", a.Hipertension);
            cmd.Parameters.AddWithValue("@ProblemasCardiacos", a.ProblemasCardiacos);
            cmd.Parameters.AddWithValue("@Embarazo", a.Embarazo);
            cmd.Parameters.AddWithValue("@Hemorragias", a.Hemorragias);
            cmd.Parameters.AddWithValue("@Fuma", a.Fuma);
            cmd.Parameters.AddWithValue("@ConsumeAlcohol", a.ConsumeAlcohol);
            cmd.Parameters.AddWithValue("@MedicamentosActuales", (object?)a.MedicamentosActuales ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)a.Observaciones ?? DBNull.Value);
        }

        private static AntecedenteMedico MapAntecedente(SqlDataReader r) => new AntecedenteMedico
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            PacienteId = r.GetInt32(r.GetOrdinal("PacienteId")),
            Alergias = r.GetBoolean(r.GetOrdinal("Alergias")),
            DetalleAlergias = r.GetString(r.GetOrdinal("DetalleAlergias")),
            Diabetes = r.GetBoolean(r.GetOrdinal("Diabetes")),
            Hipertension = r.GetBoolean(r.GetOrdinal("Hipertension")),
            ProblemasCardiacos = r.GetBoolean(r.GetOrdinal("ProblemasCardiacos")),
            Embarazo = r.GetBoolean(r.GetOrdinal("Embarazo")),
            Hemorragias = r.GetBoolean(r.GetOrdinal("Hemorragias")),
            Fuma = r.GetBoolean(r.GetOrdinal("Fuma")),
            ConsumeAlcohol = r.GetBoolean(r.GetOrdinal("ConsumeAlcohol")),
            MedicamentosActuales = r.GetString(r.GetOrdinal("MedicamentosActuales")),
            Observaciones = r.GetString(r.GetOrdinal("Observaciones")),
            FechaActualizacion = r.GetDateTime(r.GetOrdinal("FechaActualizacion"))
        };
    }
}