namespace ModeloEducacionDual.Models
{
    public class Vacante
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public string CarreraSolicitada { get; set; } = null!;
        public DateTime FechaPublicacion { get; set; } = DateTime.Now;
        public bool Activa { get; set; } = true;

        // Relación con Empresa
        public int IdEmpresa { get; set; }
        public Empresa Empresa { get; set; } = null!;

        // Relación con Postulaciones
        public ICollection<Postulacion> Postulaciones { get; set; } = new List<Postulacion>();

    }
}