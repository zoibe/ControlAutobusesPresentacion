using System.Data.SqlClient;

namespace ControlAutobusesNegocio
{
    public static class ConexionSingleton
    {
        private static SqlConnection _conexion;
        private static readonly object _lock = new object();

        
        private const string CADENA = "Server=.\\SQLEXPRESS02;Database=ControlAutobusesDB;Integrated Security=true;";

        public static SqlConnection ObtenerConexion()
        {
            if (_conexion == null)
            {
                lock (_lock)
                {
                    if (_conexion == null)
                    {
                        _conexion = new SqlConnection(CADENA);
                    }
                }
            }
            return _conexion;
        }
    }
}
