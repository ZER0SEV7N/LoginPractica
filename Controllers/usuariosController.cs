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


        public IActionResult Login()
        {
            Usuarios usuario = _daoUsuarios.login(email: Request.Form["email"], pass: Request.Form["pass"]);
            return View();
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Inicio");
        }

        [HttpPost]
        public IActionResult Registro(Usuarios model)
        {
            if(ModelState.IsValid)
            {
                _daoUsuarios.Registrar(model);
                TempData["Alerta"] = "registro completado";
                return RedirectToAction("Inicio");
            }
            
            return BadRequest("Te falta un campo por llenar");
        }

        //Registrar un nuevo usuario
        public IActionResult Registrar( )
        {
            return View();

        }
    }
}
