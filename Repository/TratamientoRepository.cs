
using Microsoft.Data.SqlClient;
using System.Data;
using SmileTech.Models;

namespace SmileTech.Repository
{
    public class TratamientoRepository
    {
        private readonly string _connectionString;

        public TratamientoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la conexión DefaultConnection.");
        }


        public List<Tratamiento> ListarPaginados(
            int page,
            int pageSize,
            string? buscar,
            out int totalRegistros)
        {
            List<Tratamiento> lista = new();

            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_listar_tratamientos_paginados", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Page", page);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);
            cmd.Parameters.AddWithValue("@Buscar",
                string.IsNullOrWhiteSpace(buscar)
                    ? DBNull.Value
                    : buscar.Trim());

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
                lista.Add(MapearTratamiento(dr));
            }

            dr.Close();

            totalRegistros = totalParam.Value != DBNull.Value
                ? Convert.ToInt32(totalParam.Value)
                : 0;

            return lista;
        }

        public Tratamiento? ObtenerPorId(int id)
        {
            Tratamiento? tratamiento = null;

            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_obtener_tratamiento", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                tratamiento = MapearTratamiento(dr);
            }

            return tratamiento;
        }


        public int Registrar(Tratamiento tratamiento)
        {
            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_registrar_tratamiento", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            AgregarParametros(cmd, tratamiento);

            cn.Open();

            object? resultado = cmd.ExecuteScalar();

            return Convert.ToInt32(resultado);
        }


        public bool Actualizar(Tratamiento tratamiento)
        {
            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_actualizar_tratamiento", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", tratamiento.Id);

            AgregarParametros(cmd, tratamiento);

            cn.Open();

            int filas = Convert.ToInt32(cmd.ExecuteScalar());

            return filas > 0;
        }

        public bool Desactivar(int id)
        {
            using SqlConnection cn = new(_connectionString);
            using SqlCommand cmd = new(
                "dbo.sp_desactivar_tratamiento", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);

            cn.Open();

            int filas = Convert.ToInt32(cmd.ExecuteScalar());

            return filas > 0;
        }

        private void AgregarParametros(
            SqlCommand cmd,
            Tratamiento tratamiento)
        {
            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 150)
                .Value = tratamiento.Nombre;

            cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, -1)
                .Value = tratamiento.Descripcion;

            cmd.Parameters.Add("@CategoriaTratamientoId", SqlDbType.Int)
                .Value = tratamiento.CategoriaTratamientoId;

            cmd.Parameters.Add("@Precio", SqlDbType.Decimal).Value =
                tratamiento.Precio;

            cmd.Parameters["@Precio"].Precision = 10;
            cmd.Parameters["@Precio"].Scale = 2;

            cmd.Parameters.Add("@DuracionMinutos", SqlDbType.Int)
                .Value = tratamiento.DuracionMinutos;

            cmd.Parameters.Add("@Activo", SqlDbType.Bit)
                .Value = tratamiento.Activo;
        }


        private Tratamiento MapearTratamiento(SqlDataReader dr)
        {
            return new Tratamiento
            {
                Id = Convert.ToInt32(dr["Id"]),
                Nombre = dr["Nombre"].ToString()!,
                Descripcion = dr["Descripcion"].ToString()!,
                CategoriaTratamientoId =
                    Convert.ToInt32(dr["CategoriaTratamientoId"]),

                CategoriaTratamiento = new CategoriaTratamiento
                {
                    Nombre = dr["NombreCategoria"].ToString()!
                },

                Precio = Convert.ToDecimal(dr["Precio"]),
                DuracionMinutos =
                    Convert.ToInt32(dr["DuracionMinutos"]),
                Activo = Convert.ToBoolean(dr["Activo"])
            };
        }
    }
}
