using System.Data;
using System.Data.SqlClient;

namespace ControlAutobusesDatos
{
    public class RutaRepository
    {
        public DataTable ObtenerTodas()
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_ObtenerRutas", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }

        public DataTable ObtenerDisponibles()
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_RutasDisponibles", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }

        public void Insertar(string nombre)
        {
            using (var cmd = new SqlCommand("sp_InsertarRuta", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public void Eliminar(int id)
        {
            using (var cmd = new SqlCommand("sp_EliminarRuta", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdRuta", id);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public void Actualizar(int id, string nombre)
        {
            using (var cmd = new SqlCommand("sp_ActualizarRuta", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdRuta", id);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public DataTable Buscar(int id)
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_BuscarRuta", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdRuta", id);
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }
    }
}
