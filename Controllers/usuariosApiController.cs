using LoginPractica.datos;
using LoginPractica.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace LoginPractica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class usuariosApiController : ControllerBase
    {
        private readonly daoUsuarios _daoUsuarios;

        public usuariosApiController(daoUsuarios daoUsuarios)
        {
            _daoUsuarios = daoUsuarios;
        }

        // POST api/Registrar
        [HttpPost("registrar")]
        public IActionResult register([FromBody] Usuarios usuario)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Datos incorrectos" });

            _daoUsuarios.Registrar(usuario);
            
            return Ok(new { success = true,
                data = usuario,
                message = "Usuario registrado" 
            });
        }

        //POST: api/Login
        [HttpPost("login")]
        public IActionResult login([FromBody] LoginRequest request)
        {
            var usuarios = _daoUsuarios.login(request.Email, request.Password);

            bool success = usuarios != null ? true : false;
            string message = success ? "Login exitoso" : "Correo o contraseña incorrectos";

            if (usuarios == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = message,
                    data = (string)null
                });

            }
            
            return Ok(new 
                { success, 
                message, 
                data = usuarios
            });
        }

    }
}