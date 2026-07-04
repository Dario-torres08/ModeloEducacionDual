using System.ComponentModel.DataAnnotations;

namespace ModeloEducacionDual.Models
{
    public class Estudiante
    {
        [Key]
        public int NumControl { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string CorreoElectronico { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Carrera { get; set; } = null!;
        public int Semestre { get; set; }

        public ICollection<Postulacion> Postulaciones { get; set; } = new List<Postulacion>();
    }
}