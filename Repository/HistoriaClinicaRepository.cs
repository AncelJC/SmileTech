using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class HistoriaClinicaRepository
    {
        private readonly string _connectionString;

        public HistoriaClinicaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR PAGINADOS ----------
        public (List<HistoriaClinica> Items, int TotalRegistros) ListarPaginados(
    int page = 1, int pageSize = 5, int? pacienteId = null)
        {
            var lista = new List<HistoriaClinica>();
            int total = 0;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_historia_paginados", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@page", page);
            cmd.Parameters.AddWithValue("@pageSize", pageSize);
            cmd.Parameters.AddWithValue("@pacienteId", (object?)pacienteId ?? DBNull.Value);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new HistoriaClinica
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    PacienteId = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                    CitaId = reader.IsDBNull(reader.GetOrdinal("CitaId"))
                                           ? null
                                           : reader.GetInt32(reader.GetOrdinal("CitaId")),
                    Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                    MotivoConsulta = reader.GetString(reader.GetOrdinal("MotivoConsulta")),
                    Diagnostico = reader.GetString(reader.GetOrdinal("Diagnostico")),
                    OdontologoId = reader.GetInt32(reader.GetOrdinal("OdontologoId")),
                    NombreOdontologo = reader.GetString(reader.GetOrdinal("NombreOdontologo")),
                    Paciente = new Paciente
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                        Nombres = reader.GetString(reader.GetOrdinal("PacienteNombre"))
                    }
                });
            }

            if (reader.NextResult() && reader.Read())
                total = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

            return (lista, total);
        }

        // ---------- OBTENER POR ID ----------
        public HistoriaClinica? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_id_historia", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;

            var h = new HistoriaClinica
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                PacienteId = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                CitaId = reader.IsDBNull(reader.GetOrdinal("CitaId"))
                                           ? null
                                           : reader.GetInt32(reader.GetOrdinal("CitaId")),
                Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                MotivoConsulta = reader.GetString(reader.GetOrdinal("MotivoConsulta")),
                Diagnostico = reader.GetString(reader.GetOrdinal("Diagnostico")),
                TratamientoRealizado = reader.GetString(reader.GetOrdinal("TratamientoRealizado")),
                Observaciones = reader.GetString(reader.GetOrdinal("Observaciones")),
                Recomendaciones = reader.GetString(reader.GetOrdinal("Recomendaciones")),
                OdontologoId = reader.GetInt32(reader.GetOrdinal("OdontologoId")),
                NombreOdontologo = reader.GetString(reader.GetOrdinal("NombreOdontologo")),
                Paciente = new Paciente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                    Nombres = reader.GetString(reader.GetOrdinal("PacienteNombre"))
                }
            };

            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    h.Detalles.Add(new DetalleHistoria
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        HistoriaClinicaId = reader.GetInt32(reader.GetOrdinal("HistoriaClinicaId")),
                        Procedimiento = reader.GetString(reader.GetOrdinal("Procedimiento")),
                        PiezaDental = reader.GetString(reader.GetOrdinal("PiezaDental")),
                        Observacion = reader.GetString(reader.GetOrdinal("Observacion")),
                        Precio = reader.GetDecimal(reader.GetOrdinal("Precio"))
                    });
                }
            }

            return h;
        }

        // ---------- AGREGAR ----------
        public int Agregar(HistoriaClinica h)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_historia", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PacienteId", h.PacienteId);
            cmd.Parameters.AddWithValue("@CitaId", (object?)h.CitaId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Fecha", h.Fecha);
            cmd.Parameters.AddWithValue("@MotivoConsulta", (object?)h.MotivoConsulta ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Diagnostico", (object?)h.Diagnostico ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TratamientoRealizado", (object?)h.TratamientoRealizado ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)h.Observaciones ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Recomendaciones", (object?)h.Recomendaciones ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OdontologoId", h.OdontologoId);
            cmd.Parameters.AddWithValue("@NombreOdontologo", (object?)h.NombreOdontologo ?? DBNull.Value);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ---------- EDITAR ----------
        public void Editar(HistoriaClinica h)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_historia", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", h.Id);
            cmd.Parameters.AddWithValue("@PacienteId", h.PacienteId);
            cmd.Parameters.AddWithValue("@CitaId", (object?)h.CitaId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Fecha", h.Fecha);
            cmd.Parameters.AddWithValue("@MotivoConsulta", (object?)h.MotivoConsulta ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Diagnostico", (object?)h.Diagnostico ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TratamientoRealizado", (object?)h.TratamientoRealizado ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)h.Observaciones ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Recomendaciones", (object?)h.Recomendaciones ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OdontologoId", h.OdontologoId);
            cmd.Parameters.AddWithValue("@NombreOdontologo", (object?)h.NombreOdontologo ?? DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ELIMINAR ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_historia", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- COMBOS ----------
        public List<Paciente> ListarPacientesCombo()
        {
            var lista = new List<Paciente>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_paciente_combo", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Paciente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombres = reader.GetString(reader.GetOrdinal("NombreCompleto"))
                });
            }
            return lista;
        }

        public List<Odontologo> ListarOdontologosCombo()
        {
            var lista = new List<Odontologo>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_odontologo_combo", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Odontologo
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombres = reader.GetString(reader.GetOrdinal("NombreCompleto"))
                });
            }
            return lista;
        }
    }
}