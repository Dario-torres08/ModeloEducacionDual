using System.ComponentModel.DataAnnotations;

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
        [Required(ErrorMessage = "Debes seleccionar un estudiante")]
        [Range(10000000, 99999999, 
        ErrorMessage = "El numero de control debe tener 8 digitos")]
        [Display(Name = "Estudiante")]
        public int NumControl { get; set; }

        [Required(ErrorMessage = "Debes seleccionar una vacante")]
        [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar una vacante valida")]
        [Display(Name = "Vacante")]
        public int IdVacante { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un estado para la postulacion")]
        [Display(Name = "Estado")]
        public EstadoPostulacion Estado { get; set; }

        public DateTime FechaPostulacion { get; set; } = DateTime.Now;

        // Navigation properties
        public Estudiante? Estudiante { get; set; } = null!;
        public Vacante? Vacante { get; set; } = null!;

    }
}