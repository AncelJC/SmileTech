using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class DetallePagoRepository
    {
        private readonly string _connectionString;

        public DetallePagoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR POR PAGO ----------
        public List<DetallePago> ListarPorPago(int pagoId)
        {
            var lista = new List<DetallePago>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_detalle_pago_por_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PagoId", pagoId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapDetalle(reader));

            return lista;
        }

        // ---------- OBTENER POR ID ----------
        public DetallePago? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_detalle_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapDetalle(reader) : null;
        }

        // ---------- AGREGAR ----------
        public int Agregar(DetallePago d)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_detalle_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PagoId", d.PagoId);
            cmd.Parameters.AddWithValue("@Concepto", d.Concepto);
            cmd.Parameters.AddWithValue("@TratamientoId", (object?)d.TratamientoId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);
            cmd.Parameters.AddWithValue("@PrecioUnitario", d.PrecioUnitario);
            cmd.Parameters.AddWithValue("@Subtotal", d.Subtotal);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ---------- EDITAR ----------
        public void Editar(DetallePago d)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_detalle_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", d.Id);
            cmd.Parameters.AddWithValue("@Concepto", d.Concepto);
            cmd.Parameters.AddWithValue("@TratamientoId", (object?)d.TratamientoId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);
            cmd.Parameters.AddWithValue("@PrecioUnitario", d.PrecioUnitario);
            cmd.Parameters.AddWithValue("@Subtotal", d.Subtotal);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- ELIMINAR ----------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_eliminar_detalle_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- RECALCULAR TOTALES ----------
        public void RecalcularTotales(int pagoId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_recalcular_totales_pago", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PagoId", pagoId);

            conn.Open();
            cmd.ExecuteNonQuery();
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

        // ---------- MAPEO ----------
        private static DetallePago MapDetalle(SqlDataReader r) => new DetallePago
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            PagoId = r.GetInt32(r.GetOrdinal("PagoId")),
            Concepto = r.GetString(r.GetOrdinal("Concepto")),
            TratamientoId = r.IsDBNull(r.GetOrdinal("TratamientoId"))
                                ? null
                                : r.GetInt32(r.GetOrdinal("TratamientoId")),
            Cantidad = r.GetInt32(r.GetOrdinal("Cantidad")),
            PrecioUnitario = r.GetDecimal(r.GetOrdinal("PrecioUnitario")),
            Subtotal = r.GetDecimal(r.GetOrdinal("Subtotal"))
        };
    }
}