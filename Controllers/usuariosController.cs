using Microsoft.AspNetCore.Mvc;
using LoginPractica.datos;
using LoginPractica.Models;
using System.Text.Json;
using LoginPractica.Servicios;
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

        //Vista para solicitar cambiar contraseña
        [HttpGet]
        public IActionResult solicitarRecuperacion()
        {
            return View();
        }

        [HttpGet]
        public IActionResult resetContrasena(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["Alerta"] = "Token no válido";
                return RedirectToAction("Inicio");

            }
            ViewBag.Token = token;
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
        public IActionResult SolicitarRecuperacion(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["Alerta"] = "Debes ingresar un correo electrónico";
                return RedirectToAction("solicitarRecuperacion");
            }

            //Generar token de recuperación
            string token = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();
            DateTime expiracion = DateTime.Now.AddHours(1);
            _daoUsuarios.TokenRecuperacion(email, token, expiracion);

            //Enviar correo con enlace de recuperación
            string link = Url.Action("resetContrasena", "usuarios", new { token = token }, Request.Scheme);
            correoServicio servicio = new correoServicio();
            bool enviado = servicio.EnviarCorreo(email, link);

            if (!enviado)
                TempData["Alerta"] = "Hubo un problema al enviar el correo, pero el token fue generado.";
            
            TempData["Alerta"] = "Se ha enviado un enlace de recuperación";
            return RedirectToAction("solicitarRecuperacion");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult resetContrasena(string token, string passNueva)
        {
            //Validar que se hayan proporcionado todos los datos necesarios
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(passNueva))
            {
                TempData["Alerta"] = "Datos incompletos";
                return RedirectToAction("Inicio");
            }

            //Cambiar la contraseña utilizando el token
            bool resultado = _daoUsuarios.CambiarContrasena(token, passNueva);

            //Mostrar mensaje según el resultado de la operación
            if (!resultado)
            {
                TempData["Alerta"] = "Hubo un problema al cambiar la contraseña";
                return RedirectToAction("Inicio");
            }

            TempData["Alerta"] = "Contraseña cambiada exitosamente";
            return RedirectToAction("Inicio");
        }
    }
}
