using System.Data;
using ControlAutobusesDatos;

namespace ControlAutobusesNegocio
{
    public class RutaNegocio
    {
        private readonly RutaRepository repo = new RutaRepository();

        public DataTable ObtenerRutas() => repo.ObtenerTodas();
        public DataTable ObtenerDisponibles() => repo.ObtenerDisponibles();

        public bool InsertarRuta(string nombre)
        {
            try { repo.Insertar(nombre); return true; } catch { return false; }
        }

        public bool EliminarRuta(int id)
        {
            try { repo.Eliminar(id); return true; } catch { return false; }
        }

        public bool ActualizarRuta(int id, string nombre)
        {
            try { repo.Actualizar(id, nombre); return true; } catch { return false; }
        }

        public DataTable BuscarRuta(int id) => repo.Buscar(id);
    }
}

