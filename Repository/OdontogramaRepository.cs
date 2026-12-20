using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class OdontogramaRepository
    {
        private readonly string _connectionString;

        public OdontogramaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR PAGINADOS ----------
        public (List<Odontograma> Items, int TotalRegistros) ListarPaginados(int page = 1, int pageSize = 5)
        {
            var lista = new List<Odontograma>();
            int total = 0;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_odontograma_paginados", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@page", page);
            cmd.Parameters.AddWithValue("@pageSize", pageSize);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Odontograma
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    PacienteId = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                    Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                    Observaciones = reader.GetString(reader.GetOrdinal("Observaciones")),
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
        public Odontograma? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_id_odontograma", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;

            var o = new Odontograma
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                PacienteId = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                Observaciones = reader.GetString(reader.GetOrdinal("Observaciones")),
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
                    o.Piezas.Add(new PiezaDental
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        OdontogramaId = reader.GetInt32(reader.GetOrdinal("OdontogramaId")),
                        NumeroPieza = reader.GetString(reader.GetOrdinal("NumeroPieza")),
                        Estado = reader.GetString(reader.GetOrdinal("Estado")),
                        Superficies = reader.GetString(reader.GetOrdinal("Superficies")),
                        Observaciones = reader.GetString(reader.GetOrdinal("Observaciones"))
                    });
                }
            }

            return o;
        }

        // ---------- AGREGAR ----------
        public int Agregar(Odontograma o)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_odontograma", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PacienteId", o.PacienteId);
            cmd.Parameters.AddWithValue("@Fecha", o.Fecha);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)o.Observaciones ?? DBNull.Value);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ---------- EDITAR ----------
        public void Editar(Odontograma o)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_odontograma", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", o.Id);
            cmd.Parameters.AddWithValue("@PacienteId", o.PacienteId);
            cmd.Parameters.AddWithValue("@Fecha", o.Fecha);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)o.Observaciones ?? DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ELIMINAR ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_odontograma", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- COMBO PACIENTES ----------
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
    }
}