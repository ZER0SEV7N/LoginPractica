using System.Data;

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
    }
}
