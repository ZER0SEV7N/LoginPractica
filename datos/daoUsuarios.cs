using LoginPractica.Database;
using LoginPractica.Models;
namespace LoginPractica.datos
{
    public class daoUsuarios
    {
        private readonly Conexion _Conexion;

        public daoUsuarios(Conexion conexion)
        {
            _Conexion = conexion;
        }

        //Registrar un nuevo usuario por medio del procedimiento almacenado
        public void Registrar(Usuarios usuario)
        {
            _Conexion.Setencia($"sp_registrar (?,?,?,?,?)");
            _Conexion.AgregarParametro(usuario.nombre);
            _Conexion.AgregarParametro(usuario.apellido);
            _Conexion.AgregarParametro(usuario.dni);
            _Conexion.AgregarParametro(usuario.email);
            _Conexion.AgregarParametro(usuario.pass);
        }

        public Usuarios login(string email, string pass)
        {
            _Conexion.Setencia($"sp_login (?,?)");
            _Conexion.AgregarParametro(email);
            _Conexion.AgregarParametro(pass);
            var dt = _Conexion.getDatatable();
            if (dt.Rows.Count > 0)
                return new Usuarios(dt.Rows[0]);
            else
                return null;
        }
    }
}
