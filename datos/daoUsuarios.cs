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

        //Login de usuario
        public Usuarios login(string email, string pass)
        {
            _Conexion.Setencia($"sp_login @p0,@p1");
            _Conexion.AgregarParametro(email);
            _Conexion.AgregarParametro(pass);

            var dt = _Conexion.getDatatable();
            if (dt.Rows.Count > 0)
                return new Usuarios(dt.Rows[0]);
            return null;
        }

        //Crear el token de recuperacion temporal
        public bool TokenRecuperacion(string email, string token, DateTime expiracion)
        {
            _Conexion.Setencia($"sp_guardarToken @p0, @p1, @p2");
            _Conexion.AgregarParametro(email);
            _Conexion.AgregarParametro(token);
            _Conexion.AgregarParametro(expiracion);
            int filas = _Conexion.ejecutar();
            return filas > 0;
        }

        //Cambiar contraseña de usuario
        public bool CambiarContrasena(string token, string nuevaContrasena)
        {
            _Conexion.Setencia($"sp_resetContrasena @p0, @p1");
            _Conexion.AgregarParametro(token);
            _Conexion.AgregarParametro(nuevaContrasena);
            var dt = _Conexion.getDatatable();

            //Devolver true si el procedimiento devuelve un success
            if (dt.Rows.Count > 0)
                return Convert.ToBoolean(dt.Rows[0]["Success"]);
           
            return false;
        }
    }
}
