using ModeloEducacionDual.Models;

namespace ModeloEducacionDual.Models
{
    public class DashboardViewModel
    {
        // Métricas principales
        public int TotalEmpresas { get; set; }
        public int TotalVacantesActivas { get; set; }
        public int TotalEstudiantes { get; set; }
        public int TotalPostulaciones { get; set; }

        // Postulaciones por estado
        public int PostulacionesPendientes { get; set; }
        public int PostulacionesAceptadas { get; set; }
        public int PostulacionesRechazadas { get; set; }

        // Listas recientes
        public List<Vacante> VacantesRecientes { get; set; } = new();
        public List<Postulacion> PostulacionesRecientes { get; set; } = new();
        public List<Empresa> EmpresasDestacadas { get; set; } = new();
    }
}

