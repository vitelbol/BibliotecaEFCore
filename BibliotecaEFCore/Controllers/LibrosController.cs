using BibliotecaEFCore.Datos;
using BibliotecaEFCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace BibliotecaEFCore.Controllers
{
    public class LibrosController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public LibrosController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }
        //GET: Libros
        public async Task<IActionResult> Index()
        {
            var libros = await _contexto.Libros.Include(l => l.Autor).ToListAsync();
            return View(libros);
        }
        public IActionResult Create()
        {
            ViewBag.AutorId = new SelectList(_contexto.Autores, "Id", "Nombre");
            ViewBag.Categorias = _contexto.Categorias.ToList();
            return View();
        }
        //POST: Libros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Libro libro, int[] categoriaSeleccionadas)
        {
            if(ModelState.IsValid)
            {
                //Asegurar coleccion
                libro.Categorias ??= new List<Categoria>();

                //Asignar categorias (N -N)
                foreach(var id in categoriaSeleccionadas)
                {
                    var categoria = await _contexto.Categorias.FindAsync(id);
                    if(categoria != null) libro.Categorias.Add(categoria);
                }

                _contexto.Add(libro);
                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); 
             }
            //Reponer ViewBag si falla la validacion
            ViewBag.AutorId = new SelectList(_contexto.Autores, "Id", "Nombre", libro.AutorId);
            ViewBag.Categorias = _contexto.Categorias.ToList();
            return View(libro);
        }
        //GET: Libros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var libro = await _contexto.Libros.Include(l => l.Categorias).FirstOrDefaultAsync(l => l.Id == id);
            if(libro == null)
            {
                return NotFound();
            }

            ViewBag.AutorId = new SelectList(_contexto.Autores, "Id", "Nombre");
            ViewBag.Categorias = _contexto.Categorias.ToList();

            return View(libro);
        }

        //POST: Libros/Edit/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Libro libro, int[] categoriaSeleccionadas)
        {
            if (id != libro.Id) return NotFound();
            if (ModelState.IsValid)
            {
                var libroBD = await _contexto.Libros.Include(l => l.Categorias).FirstOrDefaultAsync(l => l.Id == id);
                if(libroBD == null) return NotFound();
                //Actualizar campos basicos
                libroBD.Titulo = libro.Titulo;
                libroBD.AutorId = libro.AutorId;
                libroBD.Categorias.Clear();
                foreach (var catId in categoriaSeleccionadas)
                {
                    var categoria = await _contexto.Categorias.FindAsync(catId);
                    if (categoria != null) libroBD.Categorias.Add(categoria);
                }

                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            //Reponer ViewBag si falla la validacion
            ViewBag.AutorId = new SelectList(_contexto.Autores, "Id", "Nombre");
            ViewBag.Categorias = _contexto.Categorias.ToList();

            return View(libro);
        }

        //GET: Libros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var libro = await _contexto.Libros.Include(l => l.Autor).FirstOrDefaultAsync(l => l.Id == id);
            if (libro == null)
            {
                return NotFound();
            }
            return View(libro);
        }
        //POST: Libros/Delete/3
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var libro = await _contexto.Libros.Include(l => l.Categorias).FirstOrDefaultAsync(l => l.Id == id);
            if (libro != null)
            {
                //Limpiar N-N antes de eliminar
                libro.Categorias.Clear();
                _contexto.Libros.Remove(libro);
                await _contexto.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
