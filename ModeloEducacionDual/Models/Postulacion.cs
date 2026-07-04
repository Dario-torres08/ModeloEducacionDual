namespace ModeloEducacionDual.Models
{
    //Estado de la postulacion   
    public enum EstadoPostulacion
    {
        Pendiente,
        Aceptada,
        Rechazada
    }
    public class Postulacion
    {
        public int Id { get; set; }
        public int NumControl { get; set; }
        public int IdVacante { get; set; }

        public EstadoPostulacion Estado { get; set; }

        public DateTime FechaPostulacion { get; set; } = DateTime.Now;

        // Navigation properties
        public Estudiante Estudiante { get; set; } = null!;
        public Vacante Vacante { get; set; } = null!;

    }
}