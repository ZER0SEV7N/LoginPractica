using Microsoft.AspNetCore.Mvc;
using LoginPractica.datos;
using LoginPractica.Models;
using System.Text.Json;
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
            string usuarioJson = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuarioJson))
            {
                TempData["Alerta"] = "Debes iniciar sesión para acceder al dashboard";
                return RedirectToAction("Inicio");
            }

            Usuarios usuario = JsonSerializer.Deserialize<Usuarios>(usuarioJson);
            return View(usuario);
        }

        //Registrar un nuevo usuario
        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }

        //Vista para cambiar contraseña
        [HttpGet]
        public IActionResult cambiarContrasena()
        {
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
                string usuarioJson = JsonSerializer.Serialize(usuario);
                HttpContext.Session.SetString("Usuario", usuarioJson);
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
                TempData["Alerta"] = "Registro completado exitosamente";
                return RedirectToAction("Inicio");
            }

            return View("Registrar", model);
        }



        //Cambiar contraseña de usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult cambiarContrasena(contrasenaViewModel model)
        {
            if(model.email == null || model.passActual == null || model.passNueva == null)
            {
                TempData["Alerta"] = "Todos los campos son obligatorios";
                return RedirectToAction("cambiarContrasena");
            }

            _daoUsuarios.CambiarContrasena(model.email, model.passActual, model.passNueva);
            TempData["Alerta"] = "Contraseña cambiada correctamente";
            return RedirectToAction("Inicio");
        }
    }
}
