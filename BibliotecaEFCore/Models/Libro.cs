using System.ComponentModel.DataAnnotations;

namespace BibliotecaEFCore.Models
{
    public class Libro
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Debes ingresar el libro")]
        public string Titulo { get; set; }

        //clave foranea
        public int AutorId { get; set; }

        //Navegacion hacia el autor
        public Autor Autor { get; set; }

        //Relacion N-N: entre libro y categoria

        public List<Categoria> Categorias { get; set; } = new();

        //Relacion 1-N: Un libro puede tener muchos prestamos
        public List<Prestamo> Prestamos { get; set; } = new();
    }
}
