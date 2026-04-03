using BibliotecaEFCore.Data;
using BibliotecaEFCore.Datos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Configuramos cadena de conexion
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

//Llamar al metodo SeedData para poblar datos
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//    SeedData.Poblar(context);
//}
using ( var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    //Aqui puedes probar consultas EF Core
    //1. Obtener libros con su autor
    //var libros = context.Libros
    //    .Include(l => l.Autor)
    //    .ToList();
    //Console.WriteLine("Libros con autor:");
    //foreach (var libro in libros)
    //{
    //    Console.WriteLine($"- {libro.Titulo} ({libro.Autor?.Nombre})");
    //}

    ////Consulta 2: Categoria de un libro
    //var libro1 = context.Libros
    //    .Include(c => c.Categorias)
    //    .FirstOrDefault();
    //if(libro1 != null)
    //{
    //    Console.WriteLine($"Categorias de: {libro1.Titulo}");
    //    foreach(var cat in libro1.Categorias)
    //    {
    //        Console.WriteLine("- " + cat.Nombre);
    //    }
    //}

    //Consulta3: Prestamos de un usuario
    //var usuario = context.Usuarios
    //    .Include(u => u.Prestamos)
    //    .ThenInclude(p => p.Libro)
    //    .FirstOrDefault();
    //if(usuario != null)
    //{
    //    Console.WriteLine($"Prestamos de {usuario.Nombre}");
    //    foreach (var p in usuario.Prestamos)
    //    {
    //        Console.WriteLine($"{p.Libro.Titulo} - {p.FechaPrestamo}") ;
    //    }
    //}
}

app.Run();
