using BibliotecaEFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaEFCore.Datos
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        // Los DbSet se agregan en las proximas lecciones
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<TarjetaBiblioteca> TarjetasBiblioteca { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }
    }
}
