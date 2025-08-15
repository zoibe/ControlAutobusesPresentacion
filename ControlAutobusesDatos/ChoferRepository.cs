using System;
using System.Data;
using System.Data.SqlClient;

namespace ControlAutobusesDatos
{
    public class ChoferRepository
    {
        public DataTable ObtenerTodos()
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_ObtenerChoferes", Conexion.Instancia.ObtenerConexion()))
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
            using (var cmd = new SqlCommand("sp_ChoferesDisponibles", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }

        public void Insertar(string nombre, string apellido, DateTime fechaNacimiento, string cedula)
        {
            using (var cmd = new SqlCommand("sp_InsertarChofer", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Apellido", apellido);
                cmd.Parameters.AddWithValue("@FechaNacimiento", fechaNacimiento);
                cmd.Parameters.AddWithValue("@Cedula", cedula);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public void Eliminar(int id)
        {
            using (var cmd = new SqlCommand("sp_EliminarChofer", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdChofer", id);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public void Actualizar(int id, string nombre, string apellido, DateTime fechaNacimiento, string cedula)
        {
            using (var cmd = new SqlCommand("sp_ActualizarChofer", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdChofer", id);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Apellido", apellido);
                cmd.Parameters.AddWithValue("@FechaNacimiento", fechaNacimiento);
                cmd.Parameters.AddWithValue("@Cedula", cedula);
                Conexion.Instancia.Abrir();
                cmd.ExecuteNonQuery();
                Conexion.Instancia.Cerrar();
            }
        }

        public DataTable Buscar(int id)
        {
            var tabla = new DataTable();
            using (var cmd = new SqlCommand("sp_BuscarChofer", Conexion.Instancia.ObtenerConexion()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdChofer", id);
                Conexion.Instancia.Abrir();
                new SqlDataAdapter(cmd).Fill(tabla);
                Conexion.Instancia.Cerrar();
            }
            return tabla;
        }
    }
}
