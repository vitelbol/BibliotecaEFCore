namespace BibliotecaEFCore.Models
{
    public class Prestamo
    {
        public int Id { get; set; }

        //Fechas de prestamo
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        //FKs y navegaciones
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public int LibroId { get; set; }
        public Libro Libro { get; set; }

    }
}
