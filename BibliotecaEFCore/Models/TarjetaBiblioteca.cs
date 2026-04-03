namespace BibliotecaEFCore.Models
{
    public class TarjetaBiblioteca
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;

        //Clave foranea
        public int UsuarioId { get; set; }

        //Propiedad de navegacion
        public Usuario Usuario { get; set; }
    }
}
