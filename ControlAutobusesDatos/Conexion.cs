using System.Data.SqlClient;

namespace ControlAutobusesDatos
{
    public sealed class Conexion
    {
        private static readonly Conexion instancia = new Conexion();
        private SqlConnection conexion;

        
        private Conexion()
        {
            conexion = new SqlConnection(@"Server=.\SQLEXPRESS02;Database=ControlAutobusesDB;Trusted_Connection=True;");
        }

        
        public static Conexion Instancia
        {
            get { return instancia; }
        }

        
        public SqlConnection ObtenerConexion()
        {
            return conexion;
        }

        
        public void Abrir()
        {
            if (conexion.State != System.Data.ConnectionState.Open)
                conexion.Open();
        }

        
        public void Cerrar()
        {
            if (conexion.State != System.Data.ConnectionState.Closed)
                conexion.Close();
        }
    }
}
