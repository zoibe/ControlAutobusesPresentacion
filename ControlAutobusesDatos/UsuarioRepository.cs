using System;
using System.Data;
using System.Data.SqlClient;

namespace ControlAutobusesDatos
{
    public class UsuarioRepository
    {
        public DataTable ObtenerTodos()
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_ObtenerUsuarios", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }

        public void Insertar(string nombreUsuario, string clave, string rol)
        {
            using (var cmd = new SqlCommand("sp_InsertarUsuario", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                cmd.Parameters.AddWithValue("@Clave", clave);
                cmd.Parameters.AddWithValue("@Rol", rol);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public string ValidarUsuario(string nombreUsuario, string clave)
        {
            using (var cmd = new SqlCommand("sp_ValidarUsuario", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                cmd.Parameters.AddWithValue("@Clave", clave);
                Conexion.Instancia.Abrir();
                var rol = cmd.ExecuteScalar()?.ToString();
                Conexion.Instancia.Cerrar();
                return rol;
            }
        }
    }
}

