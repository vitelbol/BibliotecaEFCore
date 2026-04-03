using BibliotecaEFCore.Datos;
using BibliotecaEFCore.Models;

namespace BibliotecaEFCore.Data
{
    public static class SeedData
    {
        public static void Poblar(ApplicationDbContext context)
        {
            //Evitar duplicados
            if (context.Autores.Any()) return;

            //Autores
            var autor1 = new Autor { Nombre = "Jose Villegas" };
            var autor2 = new Autor { Nombre = "Julio Verne" };

            //Categorias
            var cat1 = new Categoria { Nombre = "Fantasia" };
            var cat2 = new Categoria { Nombre = "Clasicos" };
            var cat3 = new Categoria { Nombre = "Ciencia Ficción" };

            //Libros
            var libro1 = new Libro { Titulo = "Cien años de soledad", Autor = autor1 };
            var libro2 = new Libro { Titulo = "El amor en tiempos de colera", Autor = autor1 };
            var libro3 = new Libro { Titulo = "Viaje al centro de la tierra", Autor = autor2 };

            //Relacion N-N
            libro1.Categorias.Add(cat1);
            libro1.Categorias.Add(cat2);

            libro2.Categorias.Add(cat2);
            libro3.Categorias.Add(cat3);

            //Usuarios con su tarjeta
            var usuario1 = new Usuario
            {
                Nombre = "Juan Perez",
                TarjetaBiblioteca = new TarjetaBiblioteca { Codigo = "TARJ-001" }
            };

            var usuario2 = new Usuario
            {
                Nombre = "Maria Lopez",
                TarjetaBiblioteca = new TarjetaBiblioteca { Codigo = "TARJ-002" }
            };

            //Prestamos
            var prestamo1 = new Prestamo
            {
                Libro = libro1,
                Usuario = usuario1,
                FechaPrestamo = DateTime.Now.AddDays(-2)
            };
            var prestamo2 = new Prestamo
            {
                Libro = libro1,
                Usuario = usuario1,
                FechaPrestamo = DateTime.Now.AddDays(-1)
            };
            var prestamo3 = new Prestamo
            {
                Libro = libro2,
                Usuario = usuario1,
                FechaPrestamo = DateTime.Now
            };

            //Agregar al contexto
            context.AddRange(
                autor1, autor2,
                libro1, libro2, libro3,
                cat1, cat2, cat3,
                usuario1, usuario2,
                prestamo1, prestamo2, prestamo3
            );
            //Guardar los cambios
            context.SaveChanges();
        }

    }
}
