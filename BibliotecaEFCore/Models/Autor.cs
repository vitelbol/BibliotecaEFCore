using System.ComponentModel.DataAnnotations;

namespace BibliotecaEFCore.Models
{
    public class Autor
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Debes ingresar el nombre")]
        public string Nombre { get; set; }

        //Relacion 1-N: Un autor puede tener muchos libros
        public List<Libro> Libros { get; set; } = new();
    }
}
