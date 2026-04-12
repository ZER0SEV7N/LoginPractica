using System.Net;
using System.Net.Mail;
namespace LoginPractica.Servicios
{
    //Servicio para enviar correos electrónicos
    public class correoServicio
    {
        private readonly string _correo = "danielenriquesinger0@gmail.com";
        private readonly string _clave = "pzjjldaczbnxhekj";

        public bool EnviarCorreo(string destinatario, string enlace)
        {
            try
            {
                //Crear el mensaje de correo
                MailMessage mensaje = new MailMessage();
                mensaje.From = new MailAddress(_correo, "Sistema de Recuperación");
                mensaje.To.Add(destinatario);
                mensaje.Subject = "Recuperación de contraseña";

                //Cuerpo del correo con formato HTML
                mensaje.Body = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                        <h2>Recuperación de cuenta</h2>
                        <p>Hemos recibido una solicitud para restablecer tu contraseña.</p>
                        <p>Haz clic en el botón de abajo para crear una nueva contraseña. Este enlace es válido por 1 hora.</p>
                        <br/>
                        <a href='{enlace}' style='background-color: #0d6efd; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; font-weight: bold;'>
                            Restablecer Contraseña
                        </a>
                        <br/><br/>
                        <p style='font-size: 12px; color: #777;'>Si no solicitaste este cambio, puedes ignorar este correo.</p>
                    </div>";

                mensaje.IsBodyHtml = true;

                //Configurar el cliente SMTP para Gmail
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(_correo, _clave);
                
                //Enviar correo
                smtp.Send(mensaje);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar correo: {ex.Message}");
                return false;
            }
        }
    }
}
