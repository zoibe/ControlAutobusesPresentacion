using System.Data;
using ControlAutobusesDatos;

namespace ControlAutobusesNegocio
{
    public class AsignacionNegocio
    {
        private readonly AsignacionRepository repo = new AsignacionRepository();

        
        public DataTable ObtenerAsignaciones() => repo.ObtenerAsignaciones();

        public bool InsertarAsignacion(int choferId, int autobusId, int rutaId) => repo.Insertar(choferId, autobusId, rutaId);

        public bool EliminarAsignacion(int asignacionId) => repo.Eliminar(asignacionId);

        public DataTable BuscarAsignacion(string criterio) => repo.Buscar(criterio);
    }
}
