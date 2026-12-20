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
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
        }

        // ---------- OBTENER POR PACIENTE ----------
        public AntecedenteMedico? ObtenerPorPaciente(int pacienteId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_antecedente_por_paciente", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PacienteId", SqlDbType.Int).Value = pacienteId;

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
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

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
            AgregarParametros(cmd, a, incluirId: false, incluirPacienteId: true);

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result is null or DBNull ? 0 : Convert.ToInt32(result);
        }

        // ---------- EDITAR ----------
        public void Editar(AntecedenteMedico a)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_antecedente", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            // Cambia incluirPacienteId a false si tu SP no recibe @PacienteId
            AgregarParametros(cmd, a, incluirId: true, incluirPacienteId: true);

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
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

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
            var result = cmd.ExecuteScalar();
            return result is null or DBNull ? 0 : Convert.ToInt32(result);
        }

        // ---------- HELPERS ----------
        private static void AgregarParametros(
            SqlCommand cmd,
            AntecedenteMedico a,
            bool incluirId,
            bool incluirPacienteId)
        {
            if (incluirId)
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = a.Id;

            if (incluirPacienteId)
                cmd.Parameters.Add("@PacienteId", SqlDbType.Int).Value = a.PacienteId;

            cmd.Parameters.Add("@Alergias", SqlDbType.Bit).Value = a.Alergias;
            cmd.Parameters.Add("@DetalleAlergias", SqlDbType.NVarChar, -1).Value = a.DetalleAlergias ?? string.Empty;
            cmd.Parameters.Add("@Diabetes", SqlDbType.Bit).Value = a.Diabetes;
            cmd.Parameters.Add("@Hipertension", SqlDbType.Bit).Value = a.Hipertension;
            cmd.Parameters.Add("@ProblemasCardiacos", SqlDbType.Bit).Value = a.ProblemasCardiacos;
            cmd.Parameters.Add("@Embarazo", SqlDbType.Bit).Value = a.Embarazo;
            cmd.Parameters.Add("@Hemorragias", SqlDbType.Bit).Value = a.Hemorragias;
            cmd.Parameters.Add("@Fuma", SqlDbType.Bit).Value = a.Fuma;
            cmd.Parameters.Add("@ConsumeAlcohol", SqlDbType.Bit).Value = a.ConsumeAlcohol;
            cmd.Parameters.Add("@MedicamentosActuales", SqlDbType.NVarChar, -1).Value = a.MedicamentosActuales ?? string.Empty;
            cmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar, -1).Value = a.Observaciones ?? string.Empty;
        }

        private static string GetStringOrEmpty(SqlDataReader r, string columnName)
        {
            var ordinal = r.GetOrdinal(columnName);
            return r.IsDBNull(ordinal) ? string.Empty : r.GetString(ordinal);
        }

        private static AntecedenteMedico MapAntecedente(SqlDataReader r) => new AntecedenteMedico
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            PacienteId = r.GetInt32(r.GetOrdinal("PacienteId")),
            Alergias = r.GetBoolean(r.GetOrdinal("Alergias")),
            DetalleAlergias = GetStringOrEmpty(r, "DetalleAlergias"),
            Diabetes = r.GetBoolean(r.GetOrdinal("Diabetes")),
            Hipertension = r.GetBoolean(r.GetOrdinal("Hipertension")),
            ProblemasCardiacos = r.GetBoolean(r.GetOrdinal("ProblemasCardiacos")),
            Embarazo = r.GetBoolean(r.GetOrdinal("Embarazo")),
            Hemorragias = r.GetBoolean(r.GetOrdinal("Hemorragias")),
            Fuma = r.GetBoolean(r.GetOrdinal("Fuma")),
            ConsumeAlcohol = r.GetBoolean(r.GetOrdinal("ConsumeAlcohol")),
            MedicamentosActuales = GetStringOrEmpty(r, "MedicamentosActuales"),
            Observaciones = GetStringOrEmpty(r, "Observaciones"),
            FechaActualizacion = r.GetDateTime(r.GetOrdinal("FechaActualizacion"))
        };
    }
}