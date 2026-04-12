namespace LoginPractica.Models.Dto
{
    //Clase para solicitar la recuperacion
    public class RecuperacionRequest
    {
        public string email { get; set; }
    }

    //Clase para recibir el token y la nueva contraseña
    public class ResetearRequest
    {
        public string token { get; set; }
        public string passNueva { get; set; }
    }
}
