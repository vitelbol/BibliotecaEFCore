using BibliotecaEFCore.Datos;
using BibliotecaEFCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaEFCore.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public CategoriasController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }
        //GET: Categorias
        public async Task<IActionResult> Index()
        {
            var categorias = await _contexto.Categorias.ToListAsync();
            return View(categorias ?? Enumerable.Empty<Categoria>());
        }
        public IActionResult Create()
        {
            return View();
        }
        //POST: Categorias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Categoria categoria)
        {
            if(ModelState.IsValid)
            {
                _contexto.Add(categoria);
                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoria);
        }
        //GET: Categorias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var categoria = await _contexto.Categorias.FindAsync(id);
            if(categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        //POST: Categorias/Edit/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int Id, Categoria categoria)
        {
            if (Id != categoria.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _contexto.Update(categoria);
                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoria);
        }

        //GET: Categorias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var categoria = await _contexto.Categorias.FirstOrDefaultAsync(a => a.Id == id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }
        //POST: Categorias/Delete/3
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoria = await _contexto.Categorias.FindAsync(id);
            if (categoria != null)
            {
                _contexto.Categorias.Remove(categoria);
                await _contexto.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
