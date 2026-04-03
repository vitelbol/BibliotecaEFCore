using BibliotecaEFCore.Datos;
using BibliotecaEFCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace BibliotecaEFCore.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public UsuariosController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }
        //GET: Usuarios
        public async Task<IActionResult> Index()
        {
            var usuarios = await _contexto.Usuarios.Include(u => u.TarjetaBiblioteca).ToListAsync();
            return View(usuarios);
        }
        public IActionResult Create()
        {
            return View();
        }
        //POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if(ModelState.IsValid)
            {
                //Crear tarjeta si viene en el modelo
                if(usuario.TarjetaBiblioteca != null)
                {
                    usuario.TarjetaBiblioteca.UsuarioId = usuario.Id;
                }

                _contexto.Add(usuario);
                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); 
             }
            return View(usuario);
        }
        //GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var usuario = await _contexto.Usuarios.Include(u => u.TarjetaBiblioteca).FirstOrDefaultAsync(u => u.Id == id);
            if(usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        //POST: Usuarios/Edit/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (id != usuario.Id) return NotFound();
            if (ModelState.IsValid)
            {
                var usuarioBD = await _contexto.Usuarios.Include(u => u.TarjetaBiblioteca).FirstOrDefaultAsync(u => u.Id == id);
                if(usuarioBD == null) return NotFound();
                //Actualizar campos basicos
                usuarioBD.Nombre = usuario.Nombre;

                if (usuarioBD.TarjetaBiblioteca == null)
                {
                    usuarioBD.TarjetaBiblioteca = new TarjetaBiblioteca
                    {
                        Codigo = usuario.TarjetaBiblioteca.Codigo,
                        UsuarioId = usuarioBD.Id
                    };
                }
                else
                {
                    usuarioBD.TarjetaBiblioteca.Codigo = usuario.TarjetaBiblioteca.Codigo;
                }
                

                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(usuario);
        }

        //GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var usuario = await _contexto.Usuarios.Include(u => u.TarjetaBiblioteca).FirstOrDefaultAsync(u => u.Id == id);
            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }
        //POST: Usuarios/Delete/3
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _contexto.Usuarios.Include(u => u.TarjetaBiblioteca).FirstOrDefaultAsync(u => u.Id == id);
            if (usuario != null)
            {
                //La tarjeta se elimina automaticamente si esta configurada la relacion 1:1
                _contexto.Usuarios.Remove(usuario);
                await _contexto.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
