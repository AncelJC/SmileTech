using System.Data;
using Microsoft.Data.SqlClient;
using SmileTech.Models;

namespace SmileTech.Repositories
{
    public class PresupuestoDetalleRepository
    {
        private readonly string _connectionString;

        public PresupuestoDetalleRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- LISTAR POR PRESUPUESTO ----------
        public List<PresupuestoDetalle> ListarPorPresupuesto(int presupuestoId)
        {
            var lista = new List<PresupuestoDetalle>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_listar_presupuesto_detalle_por_presupuesto", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PresupuestoId", presupuestoId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapDetalle(reader));

            return lista;
        }

        // ---------- OBTENER POR ID ----------
        public PresupuestoDetalle? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_obtener_presupuesto_detalle", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapDetalle(reader) : null;
        }

        // ---------- AGREGAR ----------
        public int Agregar(PresupuestoDetalle d)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_agregar_presupuesto_detalle", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PresupuestoId", d.PresupuestoId);
            cmd.Parameters.AddWithValue("@Descripcion", d.Descripcion);
            cmd.Parameters.AddWithValue("@TratamientoId", (object?)d.TratamientoId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);
            cmd.Parameters.AddWithValue("@PrecioUnitario", d.PrecioUnitario);
            cmd.Parameters.AddWithValue("@Subtotal", d.Subtotal);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ---------- EDITAR ----------
        public void Editar(PresupuestoDetalle d)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_editar_presupuesto_detalle", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", d.Id);
            cmd.Parameters.AddWithValue("@Descripcion", d.Descripcion);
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
            using var cmd = new SqlCommand("sp_eliminar_presupuesto_detalle", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- RECALCULAR TOTAL ----------
        public void RecalcularTotal(int presupuestoId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_recalcular_total_presupuesto", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PresupuestoId", presupuestoId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------- LISTAR TRATAMIENTOS ACTIVOS (combo) ----------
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
        private static PresupuestoDetalle MapDetalle(SqlDataReader r) => new PresupuestoDetalle
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            PresupuestoId = r.GetInt32(r.GetOrdinal("PresupuestoId")),
            Descripcion = r.GetString(r.GetOrdinal("Descripcion")),
            TratamientoId = r.IsDBNull(r.GetOrdinal("TratamientoId"))
                                ? null
                                : r.GetInt32(r.GetOrdinal("TratamientoId")),
            Cantidad = r.GetInt32(r.GetOrdinal("Cantidad")),
            PrecioUnitario = r.GetDecimal(r.GetOrdinal("PrecioUnitario")),
            Subtotal = r.GetDecimal(r.GetOrdinal("Subtotal"))
        };
    }
}