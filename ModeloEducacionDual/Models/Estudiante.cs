using System.ComponentModel.DataAnnotations;

namespace ModeloEducacionDual.Models
{
    public class Estudiante
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El numero de control es obligatorio")]
        [Range(10000000, 99999999, ErrorMessage = "El numero de control debe tener 8 digitos")]
        [Display(Name = "Numero de control")]
        public int NumControl { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El nombre solo puede contener letras")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 100 caracteres")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El apellido solo puede contener letras")]
        [Display(Name = "Apellido")]
        public string Apellido { get; set; } = null!;

        [Required(ErrorMessage = "El correo electronico es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo electronico no es valido ")]
        [Display(Name = "Correo electronico")]
        public string CorreoElectronico { get; set; } = null!;

        [Required(ErrorMessage = "El telefono es obligatorio")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "El telefono debe tener entre 10 y 15 caracteres")]
        [Display(Name = "Telefono")]
        public string Telefono { get; set; } = null!;

        [Required(ErrorMessage = "La carrera es obligatoria")]
        [StringLength(100)]
        [Display(Name = "Carrera")]
        public string Carrera { get; set; } = null!;

        [Required(ErrorMessage = "El semestre es obligatorio")]
        [Range(1, 12, ErrorMessage = "El semestre debe estar entre 1 y 12")]
        [Display(Name = "Semestre")]
        public int Semestre { get; set; }

        public ICollection<Postulacion> Postulaciones { get; set; } = new List<Postulacion>();
    }
}

