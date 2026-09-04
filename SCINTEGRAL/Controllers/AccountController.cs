using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos; // Ajusta a tu namespace real de UsuariosDbContext
using SCINTEGRAL.DatosUsuarios;
using SCINTEGRAL.ModelsUsuarios;
using SCINTEGRAL.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace SCINTEGRAL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UsuariosDbContext _context;
        public AccountController(UsuariosDbContext context)
        {
            _context = context;
        }

        // GET: Account/Register
        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistroViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            // 1. Validar que el RPE único no exista ya
            var rpeExiste = await _context.Usuarios.AnyAsync(u => u.RPE == model.Rpe);
            if (rpeExiste)
            {
                ModelState.AddModelError("Rpe", "Este RPE ya se encuentra registrado en la empresa.");
                return View(model);
            }
            // 2. Validar que el Email único no exista ya
            var emailExiste = await _context.Usuarios.AnyAsync(u => u.Email == model.Email);
            if (emailExiste)
            {
                ModelState.AddModelError("Email", "Este correo electrónico ya está en uso.");
                return View(model);
            }
            // 3. Encriptar contraseña con BCrypt (Genera un hash exacto de 60 caracteres)
            var nuevoUsuario = new Usuario // Reemplaza por el nombre exacto de tu entidad mapeada
            {

                RPE = model.Rpe,
                Email = model.Email,
                Nombre = model.Nombre,
                Apellido_Paterno = model.ApellidoPaterno,
                Apellido_Materno = model.ApellidoMaterno,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),

                Rol = model.Rol,
                Activo = model.Activo,

                FechaCreacion = DateTime.Now
            };
            try
            {
                _context.Usuarios.Add(nuevoUsuario);
                await _context.SaveChangesAsync();
                // Guardamos un mensaje de éxito que se leerá en la vista de Login
                TempData["SuccessMessage"] = $"¡Usuario creado con éxito! Ya puedes iniciar sesión con tu RPE: {nuevoUsuario.RPE}";
                return RedirectToAction("Login");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error interno al guardar el usuario. Inténtalo de nuevo.");
                return View(model);
            }
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login() => View();

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Buscar al usuario por RPE o por Correo
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.RPE == model.Credencial || u.Email == model.Credencial);

            if (usuario != null && !usuario.Activo)
            {
                ModelState.AddModelError("", "Este usuario se encuentra desactivado. Contacta al administrador.");
                return View(model);
            }


            // Verificar la contraseña usando BCrypt
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(model.Password, usuario.PasswordHash))
            {
                ModelState.AddModelError("", "El RPE/Correo o la contraseña son incorrectos.");
                return View(model);
            }

            // 1. Crear la identidad del empleado con sus datos (Claims)
            var claims = new List<Claim>
             {
                  new Claim(ClaimTypes.NameIdentifier, usuario.RPE),
                  new Claim(ClaimTypes.Name, $"{usuario.Nombre} {usuario.Apellido_Paterno}"),
                  new Claim(ClaimTypes.Email, usuario.Email),
                  new Claim(ClaimTypes.Role, usuario.Rol)
             };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // 2. Configurar si se recuerda la sesión (botón Recordarme)
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.Recordarme,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(20)
            };

            // 3. Iniciar sesión formalmente en el sistema
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            return RedirectToAction("Index", "Home");
        }

        // Acción de Cerrar Sesión (Logout)
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
} 