namespace ModeloEducacionDual.Models
{
    public class Empresa
    {
        public int Id { get; set; }
        public string NombreEmpresa { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public string Sector { get; set; } = null!;
        public string Descripcion { get; set; } = null!;

        public ICollection<Vacante> Vacantes { get; set; } = new List<Vacante>();
    }
}