using System.ComponentModel.DataAnnotations;

namespace BibliotecaEFCore.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Debes ingresar el nombre")]
        [StringLength(120, ErrorMessage = "Maximo 120 caracteres.")]
        public string Nombre { get; set; }

        //Relacion N-N: Una categoria puede tener muchos libros

        public List<Libro> Libros { get; set; } = new();

    }
}
