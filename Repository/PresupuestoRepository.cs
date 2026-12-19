
using Microsoft.Data.SqlClient;
using System.Data;
using SmileTech.Models;

namespace SmileTech.Repository
{
    public class PresupuestoRepository
    {
        private readonly string _connectionString;

        public PresupuestoRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la conexión DefaultConnection.");
        }


        public List<Presupuesto> ListarPaginados(
            int page,
            int pageSize,
            string? buscar,
            string? estado,
            out int totalRegistros)
        {
            List<Presupuesto> lista = new();

            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_listar_presupuestos_paginados", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Page", SqlDbType.Int).Value = page;
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

            cmd.Parameters.Add("@Buscar", SqlDbType.NVarChar, 150).Value =
                string.IsNullOrWhiteSpace(buscar)
                    ? DBNull.Value
                    : buscar.Trim();

            cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(estado)
                    ? DBNull.Value
                    : estado.Trim();

            SqlParameter totalParam = new(
                "@TotalRegistros", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(totalParam);

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(MapearPresupuesto(dr));
            }

            dr.Close();

            totalRegistros = Convert.ToInt32(totalParam.Value);

            return lista;
        }


        public Presupuesto? ObtenerPorId(int id)
        {
            Presupuesto? presupuesto = null;

            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_obtener_presupuesto", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                presupuesto = MapearPresupuesto(dr);
            }

            return presupuesto;
        }


        public int Registrar(Presupuesto presupuesto)
        {
            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_registrar_presupuesto", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            AgregarParametros(cmd, presupuesto);

            cn.Open();

            object? resultado = cmd.ExecuteScalar();

            return Convert.ToInt32(resultado);
        }


        public bool Actualizar(Presupuesto presupuesto)
        {
            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_actualizar_presupuesto", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value =
                presupuesto.Id;

            AgregarParametros(cmd, presupuesto);

            cn.Open();

            int filas = Convert.ToInt32(cmd.ExecuteScalar());

            return filas > 0;
        }


        public bool Eliminar(int id)
        {
            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_eliminar_presupuesto", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cn.Open();

            int filas = Convert.ToInt32(cmd.ExecuteScalar());

            return filas > 0;
        }


        private void AgregarParametros(
            SqlCommand cmd,
            Presupuesto presupuesto)
        {
            cmd.Parameters.Add("@PacienteId", SqlDbType.Int).Value =
                presupuesto.PacienteId;

            cmd.Parameters.Add("@Fecha", SqlDbType.DateTime2).Value =
                presupuesto.Fecha;

            SqlParameter precio = cmd.Parameters.Add(
                "@Total", SqlDbType.Decimal);

            precio.Precision = 10;
            precio.Scale = 2;
            precio.Value = presupuesto.Total;

            cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, -1).Value =
                presupuesto.Estado;

            cmd.Parameters.Add("@Observaciones",
                SqlDbType.NVarChar, -1).Value =
                presupuesto.Observaciones;
        }

        private Presupuesto MapearPresupuesto(SqlDataReader dr)
        {
            return new Presupuesto
            {
                Id = Convert.ToInt32(dr["Id"]),

                PacienteId = Convert.ToInt32(dr["PacienteId"]),

                Fecha = Convert.ToDateTime(dr["Fecha"]),

                Total = Convert.ToDecimal(dr["Total"]),

                Estado = dr["Estado"].ToString()!,

                Observaciones = dr["Observaciones"].ToString()!
            };
        }
    }
}
