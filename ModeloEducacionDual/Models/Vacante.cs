using System.ComponentModel.DataAnnotations;

namespace ModeloEducacionDual.Models
{
    public class Vacante
    {
        public int Id { get; set; }

[Required(ErrorMessage = "El titulo es obligatorio")]
        [StringLength(200, MinimumLength = 5, 
        ErrorMessage = "El titulo debe tener entre 5 y 200 caracteres")]
        [Display(Name = "Titulo")]
        public string Titulo { get; set; } = null!;

[Required(ErrorMessage = "La descripcion es obligatoria")]
        [StringLength( 1000, MinimumLength = 10,
        ErrorMessage = "La descripcion debe tener entre 10 y 1000 caracteres")]
        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; } = null!;

[Required(ErrorMessage = "La carrera solicitada es obligatoria")]
        [StringLength(100, MinimumLength = 2,
        ErrorMessage = "La carrera solicitada debe tener entre 2 y 100 caracteres")]
        [Display(Name = "Carrera solicitada")]
        public string CarreraSolicitada { get; set; } = null!;

        [Display(Name = "Fecha de publicacion")]
        [DataType(DataType.Date)]
        public DateTime FechaPublicacion { get; set; } = DateTime.Now;
       
        [Display(Name = "Vacante activa")]
        public bool Activa { get; set; } = true;

        // Relación con Empresa
        [Required(ErrorMessage = "Debes seleccionar una empresa")]
        [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar una empresa valida")]
        [Display(Name = "Empresa")]
        public int IdEmpresa { get; set; }

        public Empresa? Empresa { get; set; } = null!;
         // Relación con Postulaciones
        public ICollection<Postulacion> Postulaciones { get; set; } = new List<Postulacion>();

    }
}