using System.ComponentModel.DataAnnotations;

namespace ModeloEducacionDual.Models
{
    public class Empresa
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre de la empresa es obligatorio")]
       
[StringLength(200, MinimumLength = 2,
        ErrorMessage = "El nombre de la empresa debe tener entre 2 y 200 caracteres")]

        [Display(Name = "Nombre de la empresa")]
        public string NombreEmpresa { get; set; } = null!;

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del correo no es valido")]
        [StringLength(150)]
        [Display(Name = "Correo electronico")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "El telefono es obligatorio")]
        [Phone(ErrorMessage = "El formato del telefono no es valido")]
        [StringLength(20)]
        [Display(Name = "Telefono")]
        public string Telefono { get; set; } = null!;

        [Required(ErrorMessage = "La direccion es obligatoria")]
        [StringLength(300)]
        [Display(Name = "Direccion")]
        public string Direccion { get; set; } = null!;

        [Required(ErrorMessage = "El sector es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Sector")]
        public string Sector { get; set; } = null!;

        [Required(ErrorMessage = "La descripcion es obligatoria")]
[StringLength(1000, MinimumLength = 10,
        ErrorMessage = "La descripcion debe tener entre 10 y 1000 caracteres")]
        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; } = null!;

        public ICollection<Vacante> Vacantes { get; set; } = new List<Vacante>();
    }
}