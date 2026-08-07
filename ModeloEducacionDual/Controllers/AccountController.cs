using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ModeloEducacionDual.Models;

namespace ModeloEducacionDual.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultado = await _signInManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RecordarMe, lockoutOnFailure: true
                );

if (resultado.Succeeded)
                {
                    var usuario = await _userManager.FindByEmailAsync(model.Email);
                    var rol = "Estudiante";

                    if (usuario != null)
                    {
                        var roles = await _userManager.GetRolesAsync(usuario);
                        rol = roles.FirstOrDefault() ?? "Estudiante";
                    }

                    // Redirigir según rol
                    return rol switch
                    {
                        "CoordinadorITH" => RedirectToAction("Index",   "Home"),
                        "Empresa"        => RedirectToAction("Index",   "Vacante"),
                        "Estudiante"     => RedirectToAction("Index",   "Postulacion"),
                        _                => RedirectToAction("Index",   "Home")
                    };
                }

                if (resultado.IsLockedOut)
                    ModelState.AddModelError("", "Cuenta bloqueada. Intenta en 10 minutos.");
                else
                    ModelState.AddModelError("", "Correo o contraseña incorrectos.");
            }

            return View(model);
        }

        // GET: /Account/Registro
        public IActionResult Registro()
        {
            return View();
        }

        // POST: /Account/Registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (ModelState.IsValid)
            {
                var usuario = new IdentityUser { UserName = model.Email, Email = model.Email };
                var resultado = await _userManager.CreateAsync(usuario, model.Password);

                if (resultado.Succeeded)
                {
                    // Crear el rol si no existe y asignarlo al usuario
                    var rol = string.IsNullOrWhiteSpace(model.Rol) ? "Estudiante" : model.Rol;
                    if (!await _roleManager.RoleExistsAsync(rol))
                    {
                        await _roleManager.CreateAsync(new IdentityRole(rol));
                    }

                    await _userManager.AddToRoleAsync(usuario, rol);

                    await _signInManager.SignInAsync(usuario, isPersistent: false);

                    return rol switch
                    {
                        "CoordinadorITH" => RedirectToAction("Index", "Home"),
                        "Empresa"        => RedirectToAction("Index", "Vacante"),
                        _                => RedirectToAction("Index", "Postulacion")
                    };
                }

                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
