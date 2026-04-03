using BibliotecaEFCore.Datos;
using BibliotecaEFCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaEFCore.Controllers
{
    public class AutoresController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public AutoresController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }
        //GET: Autores
        public async Task<IActionResult> Index()
        {
            var autores = await _contexto.Autores.ToListAsync();
            return View(autores ?? Enumerable.Empty<Autor>());
        }
        public IActionResult Create()
        {
            return View();
        }
        //POST: Autores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Autor autor)
        {
            if(ModelState.IsValid)
            {
                _contexto.Add(autor);
                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(autor);
        }
        //GET: Autores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var autor = await _contexto.Autores.FindAsync(id);
            if(autor == null)
            {
                return NotFound();
            }
            return View(autor);
        }

        //POST: Autores/Edit/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int Id, Autor autor)
        {
            if (Id != autor.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _contexto.Update(autor);
                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(autor);
        }

        //GET: Autores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var autor = await _contexto.Autores.FirstOrDefaultAsync(a => a.Id == id);
            if (autor == null)
            {
                return NotFound();
            }
            return View(autor);
        }
        //POST: Autores/Delete/3
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var autor = await _contexto.Autores.FindAsync(id);
            if (autor != null)
            {
                _contexto.Autores.Remove(autor);
                await _contexto.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
