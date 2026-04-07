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
            _Conexion.Setencia($"sp_registrar @p0,@p1,@p2,@p3,@p4");
            _Conexion.AgregarParametro(usuario.nombre);
            _Conexion.AgregarParametro(usuario.apellido);
            _Conexion.AgregarParametro(usuario.dni);
            _Conexion.AgregarParametro(usuario.email);
            _Conexion.AgregarParametro(usuario.pass);
            _Conexion.ejecutar();
        }

        public Usuarios login(string email, string pass)
        {
            _Conexion.Setencia($"sp_login @p0,@p1");
            _Conexion.AgregarParametro(email);
            _Conexion.AgregarParametro(pass);
            _Conexion.ejecutar();

            var dt = _Conexion.getDatatable();
            if (dt.Rows.Count > 0)
                return new Usuarios(dt.Rows[0]);
            return null;
        }
    }
}
