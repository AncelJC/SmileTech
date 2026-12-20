using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class PagoRepository
    {
        private readonly string _connectionString;

        public PagoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR PAGINADOS ----------
        public (List<Pago> Items, int TotalRegistros) ListarPaginados(int page = 1, int pageSize = 5)
        {
            var lista = new List<Pago>();
            int total = 0;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_pago_paginados", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@page", page);
            cmd.Parameters.AddWithValue("@pageSize", pageSize);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Pago
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    PacienteId = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                    CitaId = reader.IsDBNull(reader.GetOrdinal("CitaId"))
                                        ? null
                                        : reader.GetInt32(reader.GetOrdinal("CitaId")),
                    Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                    MetodoPago = reader.GetString(reader.GetOrdinal("MetodoPago")),
                    Total = reader.GetDecimal(reader.GetOrdinal("Total")),
                    MontoPagado = reader.GetDecimal(reader.GetOrdinal("MontoPagado")),
                    Saldo = reader.GetDecimal(reader.GetOrdinal("Saldo")),
                    Estado = reader.GetString(reader.GetOrdinal("Estado")),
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
        public Pago? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_id_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;

            var p = new Pago
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                PacienteId = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                CitaId = reader.IsDBNull(reader.GetOrdinal("CitaId"))
                                    ? null
                                    : reader.GetInt32(reader.GetOrdinal("CitaId")),
                Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                MetodoPago = reader.GetString(reader.GetOrdinal("MetodoPago")),
                Total = reader.GetDecimal(reader.GetOrdinal("Total")),
                MontoPagado = reader.GetDecimal(reader.GetOrdinal("MontoPagado")),
                Saldo = reader.GetDecimal(reader.GetOrdinal("Saldo")),
                Estado = reader.GetString(reader.GetOrdinal("Estado")),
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
                    p.Detalles.Add(new DetallePago
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        PagoId = reader.GetInt32(reader.GetOrdinal("PagoId")),
                        Concepto = reader.GetString(reader.GetOrdinal("Concepto")),
                        TratamientoId = reader.IsDBNull(reader.GetOrdinal("TratamientoId"))
                                            ? null
                                            : reader.GetInt32(reader.GetOrdinal("TratamientoId")),
                        Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad")),
                        PrecioUnitario = reader.GetDecimal(reader.GetOrdinal("PrecioUnitario")),
                        Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal"))
                    });
                }
            }

            return p;
        }

        // ---------- AGREGAR (con detalles) ----------
        public int Agregar(Pago p)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@PacienteId", SqlDbType.Int).Value = p.PacienteId;

            var citaParam = cmd.Parameters.Add("@CitaId", SqlDbType.Int);
            citaParam.Value = (p.CitaId.HasValue && p.CitaId.Value > 0) ? p.CitaId.Value : DBNull.Value;

            cmd.Parameters.Add("@Fecha", SqlDbType.DateTime2).Value = p.Fecha;

            var metodoParam = cmd.Parameters.Add("@MetodoPago", SqlDbType.NVarChar, -1);
            metodoParam.Value = string.IsNullOrWhiteSpace(p.MetodoPago) ? "Efectivo" : p.MetodoPago.Trim();

            var totalParam = cmd.Parameters.Add("@Total", SqlDbType.Decimal);
            totalParam.Precision = 10;
            totalParam.Scale = 2;
            totalParam.Value = p.Total;

            var montoParam = cmd.Parameters.Add("@MontoPagado", SqlDbType.Decimal);
            montoParam.Precision = 10;
            montoParam.Scale = 2;
            montoParam.Value = p.MontoPagado;

            var saldoParam = cmd.Parameters.Add("@Saldo", SqlDbType.Decimal);
            saldoParam.Precision = 10;
            saldoParam.Scale = 2;
            saldoParam.Value = p.Saldo;

            cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, -1).Value = p.Estado;

            var obsParam = cmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar, -1);
            obsParam.Value = p.Observaciones ?? string.Empty;

            var detallesParaJson = (p.Detalles ?? new List<DetallePago>())
                .Select(d => new
                {
                    d.Concepto,
                    TratamientoId = (d.TratamientoId.HasValue && d.TratamientoId.Value > 0)
                        ? d.TratamientoId.Value
                        : (int?)null,
                    d.Cantidad,
                    d.PrecioUnitario,
                    d.Subtotal
                })
                .ToList();

            var jsonParam = cmd.Parameters.Add("@DetallesJson", SqlDbType.NVarChar, -1);
            jsonParam.Value = JsonSerializer.Serialize(detallesParaJson);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
        }

        // ---------- EDITAR (solo cabecera) ----------
        public void Editar(Pago p)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", p.Id);
            cmd.Parameters.AddWithValue("@PacienteId", p.PacienteId);
            cmd.Parameters.AddWithValue("@CitaId", (object?)p.CitaId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Fecha", p.Fecha);
            cmd.Parameters.AddWithValue("@MetodoPago", (object?)p.MetodoPago ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Total", p.Total);
            cmd.Parameters.AddWithValue("@MontoPagado", p.MontoPagado);
            cmd.Parameters.AddWithValue("@Saldo", p.Saldo);
            cmd.Parameters.AddWithValue("@Estado", p.Estado);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)p.Observaciones ?? DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }



        // ---------- CAMBIAR ESTADO ----------
        public void CambiarEstado(int id, string estado)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_cambiar_estado_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Estado", estado);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ELIMINAR ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_pago", conn)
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

        // ---------- COMBO TRATAMIENTOS ----------
        public List<Tratamiento> ListarTratamientosActivos()
        {
            var lista = new List<Tratamiento>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_tratamiento_activos", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Tratamiento
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
                    DuracionMinutos = reader.GetInt32(reader.GetOrdinal("DuracionMinutos"))
                });
            }
            return lista;
        }
    }
}