using LoginPractica.datos;
using LoginPractica.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LoginPractica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class usuariosapiController : ControllerBase
    {
        private readonly daoUsuarios _daoUsuarios;

        public usuariosapiController(daoUsuarios daoUsuarios)
        {
            _daoUsuarios = daoUsuarios;
        }

        // POST api/Register
        [HttpPost]
        public IActionResult register([FromBody] Usuarios usuario)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Datos incorrectos" });
            _daoUsuarios.Registrar(usuario);
            string jsonString = JsonSerializer.Serialize(usuario);
            return Ok(new { success = true, message = "Usuario registrado", data = jsonString });
        }
        // POST: api/Login
        [HttpPost]
        public IActionResult login([FromBody] string email, [FromBody] string password)
        {
            var usuarios = _daoUsuarios.login(email, password);
            if (usuarios == null)
            {
                return Unauthorized("Correo o contraseña incorrectos");
                
            }
            bool success = _daoUsuarios.login(email, password) != null ? true : false;
            string jsonString = JsonSerializer.Serialize(usuarios);
            string message = success ? "Login exitoso" : "Correo o contraseña incorrectos";
            return Ok(new { success, message, data = jsonString });
            
        }

    }
}
