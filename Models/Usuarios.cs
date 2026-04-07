using System.Data;
using System.Security.Cryptography;

namespace LoginPractica.Models
{
    public class Usuarios
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }
        public string dni { get; set; }
        public string email { get; set; }
        public string pass { get; set; }

        public Usuarios() { }

        public Usuarios(DataRow dr)
        {
            id = int.Parse(dr["id"].ToString());
            nombre = dr["nombre"].ToString();
            apellido = dr["apellido"].ToString();
            dni = dr["dni"].ToString();
            email = dr["email"].ToString();
            pass = dr["pass"].ToString();
        }

        public void EncriptarPass()
        {
            var shad256 = SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(pass);
            var hash = shad256.ComputeHash(bytes);
            pass = Convert.ToBase64String(hash);
        }
    }
}
