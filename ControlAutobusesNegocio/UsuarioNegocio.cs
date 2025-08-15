using System;
using System.Data.SqlClient;

namespace ControlAutobusesNegocio
{
    public class UsuarioNegocio
    {
        private readonly string connectionString = @"Server=.\SQLEXPRESS02;Database=ControlAutobusesDB;Trusted_Connection=True;";

        
        public bool ValidarUsuario(string usuario, string contrasena, string rol = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Rol FROM Usuarios WHERE Usuario = @usuario AND Contrasena = @contrasena";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        if (!string.IsNullOrEmpty(rol))
                            return result.ToString().Equals(rol, StringComparison.OrdinalIgnoreCase);
                        return true;
                    }
                    return false;
                }
            }
        }

        
        public bool RegistrarUsuario(string usuario, string contrasena, string rol)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena) || string.IsNullOrWhiteSpace(rol))
                return false;

            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string checkQuery = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @usuario";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@usuario", usuario);
                    int existe = (int)checkCmd.ExecuteScalar();
                    if (existe > 0) return false;
                }

                string insertQuery = "INSERT INTO Usuarios (Usuario, Contrasena, Rol) VALUES (@usuario, @contrasena, @rol)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);
                    cmd.Parameters.AddWithValue("@rol", rol);
                    cmd.ExecuteNonQuery();
                }
            }
            return true;
        }
    }
}
