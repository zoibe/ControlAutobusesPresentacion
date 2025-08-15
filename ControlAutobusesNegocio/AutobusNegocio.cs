using System.Data;
using ControlAutobusesDatos;

namespace ControlAutobusesNegocio
{
    public class AutobusNegocio
    {
        private readonly AutobusRepository repo = new AutobusRepository();

        public DataTable ObtenerAutobuses() => repo.ObtenerTodos();
        public DataTable ObtenerDisponibles() => repo.ObtenerDisponibles();

        public bool InsertarAutobus(string marca, string modelo, string placa, string color, int anio)
        {
            try { repo.Insertar(marca, modelo, placa, color, anio); return true; } catch { return false; }
        }

        public bool EliminarAutobus(int id)
        {
            try { repo.Eliminar(id); return true; } catch { return false; }
        }

        public bool ActualizarAutobus(int id, string marca, string modelo, string placa, string color, int anio)
        {
            try { repo.Actualizar(id, marca, modelo, placa, color, anio); return true; } catch { return false; }
        }

        public DataTable BuscarAutobus(int id) => repo.Buscar(id);
    }
}

