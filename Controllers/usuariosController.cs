using Microsoft.AspNetCore.Mvc;
using LoginPractica.datos;
using LoginPractica.Models;
namespace LoginPractica.Controllers
{
    public class usuariosController : Controller
    {
        private readonly daoUsuarios _daoUsuarios;

        public usuariosController(daoUsuarios daoUsuarios)
        {
            _daoUsuarios = daoUsuarios;
        }

        //Vista de inicio de sesión
        [HttpGet]
        public IActionResult Inicio()
        {
            return View();
        }

        //Vista del dashboard
        [HttpGet]
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                TempData["Alerta"] = "Debes iniciar sesión para acceder al dashboard";
                return RedirectToAction("Inicio");
            }

            ViewBag.NombreUsuario = HttpContext.Session.GetString("UsuarioNombre");
            return View();
        }

        //Registrar un nuevo usuario
        [HttpGet]
        public IActionResult Registrar()
        {
            if (HttpContext.Session.GetString("UsuarioEmail") != null)
                return RedirectToAction("Dashboard");

            return View();
        }

        //Cerrar sesión
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Inicio");
        }

        //Login de usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(Usuarios model)
        {
            Usuarios usuario = _daoUsuarios.login(email: model.email, pass: model.pass);
            if(usuario != null) {
                HttpContext.Session.SetInt32("UsuarioId", usuario.id);
                HttpContext.Session.SetString("UsuarioEmail", usuario.email);
                HttpContext.Session.SetString("UsuarioNombre", $"{usuario.nombre} {usuario.apellido}");
                return RedirectToAction("Dashboard");    
            }
            else
            {
                TempData["Alerta"] = "Correo o contreña incorrectos";
                return RedirectToAction("Inicio");
            }
        }

        //Registrar un nuevo usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registro(Usuarios model)
        {
            if(ModelState.IsValid)
            {
                _daoUsuarios.Registrar(model);
                TempData["Alerta"] = "registro completado";
                return RedirectToAction("Inicio");
            }

            return View("Registrar", model);
        }

        //Vista para cambiar contraseña
        [HttpGet]
        public IActionResult cambiarContrasena()
        {
            return View();
        }

        //Cambiar contraseña de usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult cambiarContrasena(string email, string contrasenaActual, string contrasenaNueva)
        {
            if(email == null || contrasenaActual == null || contrasenaNueva == null)
            {
                TempData["Alerta"] = "Todos los campos son obligatorios";
                return RedirectToAction("cambiarContrasena");
            }

            _daoUsuarios.CambiarContrasena(email, contrasenaActual, contrasenaNueva);
            TempData["Alerta"] = "Contraseña cambiada correctamente";
            return RedirectToAction("Inicio");
        }
    }
}
