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

        public IActionResult Inicio()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(Usuarios model)
        {
            Usuarios usuario = _daoUsuarios.login(email: model.email, pass: model.pass);
            if(usuario != null) {
                return RedirectToAction("Dashboard", usuario);    
            }
            else
            {
                TempData["Alerta"] = "Correo o contreña incorrectos";
                return RedirectToAction("Inicio");
            }
        }

        public IActionResult Dashboard(Usuarios usuario)
        {
            return View(usuario);
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Inicio");
        }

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

            TempData["Alerta"] = "Error datos incorrectos";
            return null;
        }

        //Registrar un nuevo usuario
        public IActionResult Registrar()
        {
            return View();
        }
    }
}
