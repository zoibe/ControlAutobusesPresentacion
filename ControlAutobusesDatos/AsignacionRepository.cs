using System.Data;
using System.Data.SqlClient;

namespace ControlAutobusesDatos
{
    public class AsignacionRepository
    {
        
        public DataTable ObtenerAsignaciones()
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_ObtenerAsignaciones", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }

        
        public bool Insertar(int choferId, int autobusId, int rutaId)
        {
            using (var cmd = new SqlCommand("sp_InsertarAsignacion", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdChofer", choferId);
                cmd.Parameters.AddWithValue("@IdAutobus", autobusId);
                cmd.Parameters.AddWithValue("@IdRuta", rutaId);

                
                var retParam = new SqlParameter("@RetVal", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue };
                cmd.Parameters.Add(retParam);

                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                int retorno = (int)retParam.Value;
                Conexion.Instancia.Cerrar();

                return retorno == 1;
            }
        }

        
        public bool Eliminar(int asignacionId)
        {
            using (var cmd = new SqlCommand("sp_EliminarAsignacion", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAsignacion", asignacionId);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
                return true;
            }
        }

        
        public DataTable Buscar(string criterio)
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_BuscarAsignacion", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Criterio", criterio);
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }
    }
}
