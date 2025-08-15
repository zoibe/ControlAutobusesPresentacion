using System;
using System.Data;
using ControlAutobusesDatos;

namespace ControlAutobusesNegocio
{
    public class ChoferNegocio
    {
        private readonly ChoferRepository repo = new ChoferRepository();

        
        public DataTable ObtenerChoferes() => repo.ObtenerTodos();
        public DataTable ObtenerDisponibles() => repo.ObtenerDisponibles();

        public bool InsertarChofer(string nombre, string apellido, DateTime fechaNacimiento, string cedula)
        {
            try { repo.Insertar(nombre, apellido, fechaNacimiento, cedula); return true; }
            catch { return false; }
        }

        
        public bool EliminarChofer(int id)
        {
            try { repo.Eliminar(id); return true; } catch { return false; }
        }

        public bool ActualizarChofer(int id, string nombre, string apellido, DateTime fechaNacimiento, string cedula)
        {
            try { repo.Actualizar(id, nombre, apellido, fechaNacimiento, cedula); return true; } catch { return false; }
        }

        public DataTable BuscarChofer(int id) => repo.Buscar(id);
    }
}
