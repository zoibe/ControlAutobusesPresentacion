using System.Data;
using System.Data.SqlClient;

namespace ControlAutobusesDatos
{
    public class AutobusRepository
    {
        public DataTable ObtenerTodos()
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_ObtenerAutobuses", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }

        public DataTable ObtenerDisponibles()
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_AutobusesDisponibles", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }

        public void Insertar(string marca, string modelo, string placa, string color, int anio)
        {
            using (var cmd = new SqlCommand("sp_InsertarAutobus", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Marca", marca);
                cmd.Parameters.AddWithValue("@Modelo", modelo);
                cmd.Parameters.AddWithValue("@Placa", placa);
                cmd.Parameters.AddWithValue("@Color", color);
                cmd.Parameters.AddWithValue("@Anio", anio);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public void Eliminar(int id)
        {
            using (var cmd = new SqlCommand("sp_EliminarAutobus", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAutobus", id);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public void Actualizar(int id, string marca, string modelo, string placa, string color, int anio)
        {
            using (var cmd = new SqlCommand("sp_ActualizarAutobus", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAutobus", id);
                cmd.Parameters.AddWithValue("@Marca", marca);
                cmd.Parameters.AddWithValue("@Modelo", modelo);
                cmd.Parameters.AddWithValue("@Placa", placa);
                cmd.Parameters.AddWithValue("@Color", color);
                cmd.Parameters.AddWithValue("@Anio", anio);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public DataTable Buscar(int id)
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_BuscarAutobus", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAutobus", id);
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }
    }
}
