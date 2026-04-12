using LoginPractica.datos;
using LoginPractica.Models;
using Microsoft.AspNetCore.Identity.Data;
using LoginPractica.Servicios;
using Microsoft.AspNetCore.Mvc;
using LoginPractica.Models.Dto;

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

        // POST api/usuariosApi/registrar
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

        //POST: api/usuariosApi/Login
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

        //POST: api/usuariosApi/solicitarRecuperacion
        [HttpPost("solicitarRecuperacion")]
        public IActionResult solicitarRecuperacion([FromBody] RecuperacionRequest request)
        {

            //Generar token de recuperación
            string token = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();
            DateTime expiracion = DateTime.Now.AddHours(1);
            bool correoExiste = _daoUsuarios.TokenRecuperacion(request.email, token, expiracion);
            if (correoExiste)
            {
                string link = $"http://127.0.0.1:5500/resetContrasena.html?token={token}";
                correoServicio servicio = new correoServicio();
                servicio.EnviarCorreo(request.email, link);
            }
            string message = correoExiste ? "Se ha enviado un enlace de recuperación a tu bandeja." : "Error al enviar correo, revise la configuracion SMTP";

            if (!correoExiste)
                return BadRequest(new
                {
                    success = false,
                    message = "Correo no válido"
                });

            return Ok(new { success = true, 
                message
            });
        }

        //POST: api/usuariosApi/resetContrasena
        [HttpPost("resetContrasena")]
        public IActionResult ResetContrasena([FromBody] ResetearRequest request)
        {
            if (string.IsNullOrEmpty(request.token) || string.IsNullOrEmpty(request.passNueva))
                return BadRequest(new { success = false, message = "Faltan datos obligatorios." });

            bool exito = _daoUsuarios.CambiarContrasena(request.token, request.passNueva);

            if (!exito)
                return BadRequest(new { success = false, message = "El enlace de recuperación es inválido o ha expirado." });
                
            return Ok(new { success = true, message = "Contraseña actualizada correctamente. Ya puedes iniciar sesión." });
        }
    }
}