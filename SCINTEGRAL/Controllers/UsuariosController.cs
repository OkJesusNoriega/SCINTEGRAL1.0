using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.DatosUsuarios;
using SCINTEGRAL.ModelsUsuarios;
using Microsoft.AspNetCore.Authorization;

namespace SCINTEGRAL.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly UsuariosDbContext _context;

        public UsuariosController(UsuariosDbContext context)
        {
            _context = context;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            return View(await _context.Usuarios.ToListAsync());
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(m => m.IdUsuario == id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Usuarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RPE,Email,Nombre,Apellido_Paterno,Apellido_Materno,PasswordHash,Rol,Activo")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                // 1. Validar duplicados antes de insertar
                if (await _context.Usuarios.AnyAsync(u => u.RPE == usuario.RPE))
                {
                    ModelState.AddModelError("RPE", "Este RPE ya existe.");
                    return View(usuario);
                }

                // 2. Encriptar el password ingresado antes de ir a la BD
                usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(usuario.PasswordHash);
                usuario.FechaCreacion = DateTime.Now;

                _context.Add(usuario);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdUsuario,RPE,Email,Nombre,Apellido_Paterno,Apellido_Materno,PasswordHash,Rol,Activo")]
    Usuario usuario)
        {
            if (id != usuario.IdUsuario)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            // Buscar el usuario original en la BD
            var usuarioDb = await _context.Usuarios.FindAsync(id);

            if (usuarioDb == null)
            {
                return NotFound();
            }

            // Actualizar únicamente los campos permitidos
            usuarioDb.RPE = usuario.RPE;
            usuarioDb.Email = usuario.Email;
            usuarioDb.Nombre = usuario.Nombre;
            usuarioDb.Apellido_Paterno = usuario.Apellido_Paterno;
            usuarioDb.Apellido_Materno = usuario.Apellido_Materno;
            usuarioDb.Rol = usuario.Rol;
            usuarioDb.Activo = usuario.Activo;

            // Solo cambiar la contraseña si el administrador escribió una nueva
            if (!string.IsNullOrWhiteSpace(usuario.PasswordHash))
            {
                usuarioDb.PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(usuario.PasswordHash);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioDb = await _context.Usuarios
              .AsNoTracking()
              .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuarioDb == null)
            {
                return NotFound();
            }

            return View(usuarioDb);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
       
        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.IdUsuario == id);
        }
    }
}
