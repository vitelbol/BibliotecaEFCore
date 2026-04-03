using System.ComponentModel.DataAnnotations;

namespace BibliotecaEFCore.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Debes ingresar el nombre del usuario")]
        public string Nombre { get; set; } = string.Empty;

        //Relacion: 1-1
        [Required(ErrorMessage = "Debes el codigo de la tarjeta")]
        public TarjetaBiblioteca TarjetaBiblioteca { get; set; }

        //Relacion: 1-N  un usuario puede tener muchos prestamos
        public List<Prestamo> Prestamos { get; set; }
    }
}
