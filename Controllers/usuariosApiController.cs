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
                return BadRequest(new 
                { 
                    success = false, 
                    data = (string)null,
                    message = "Datos incorrectos" });

            _daoUsuarios.Registrar(usuario);
            
            return Ok(new { 
                success = true,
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

            //Si el login no es exitoso
            if (usuarios == null)
            {
                return Unauthorized(new
                {
                    success,
                    data = (string)null,
                    message
                });

            }

            //Si el login es exitoso
            return Ok(new 
                { success,
                data = usuarios,
                message
            });
        }


        //PATCH: api/cambiarContrasena
        [HttpPatch("cambiarContrasena")]
        public IActionResult cambiarContrasena([FromBody] contrasenaViewModel model)
        { 
            //Validar que se hayan proporcionado todos los datos necesarios
            if (model.email == null || model.passActual == null || model.passNueva == null)
                return BadRequest(new
                {
                    success = false,
                    message = "Faltan datos"
                });

            //Validar que la contraseña nueva no sea igual a la actual
            if (model.passActual == model.passNueva)
                return BadRequest(new
                {
                    success = false,
                    message = "La contraseña nueva no puede ser igual a la actual"
                });

            _daoUsuarios.CambiarContrasena(model.email, model.passActual, model.passNueva);

            return Ok(new
            {
                success = true,
                message = "Contraseña cambiada"
            });
        }
    }
}