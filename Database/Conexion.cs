using Microsoft.Data.SqlClient;
using System.Data;
namespace LoginPractica.Database
{
    public class Conexion
    {
        SqlConnection cn = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;

        public Conexion(string sql)
        {
            cn = new SqlConnection(sql);
            cmd = new SqlCommand("", cn);
            da = new SqlDataAdapter(cmd);
        }

        //Funcion para establecer la consulta SQL a ejecutar
        internal void Setencia(string sql)
        {
            cmd.CommandText = sql;
            cmd.Parameters.Clear();
        }

        //Funcion para obtener un DataTable a partir de la consulta SQL
        internal DataTable getDatatable()
        {
            DataTable dt = new DataTable();
            da.SelectCommand = cmd;
            da.Fill(dt);
            return dt;
        }

        //Funcion para agregar parametros a los comandos SQL
        internal void AgregarParametro(object valor)
        {
            string paramName = "@p" + cmd.Parameters.Count;
            cmd.Parameters.AddWithValue(paramName, valor ?? DBNull.Value);
        }

        //Funcion para ejecutar comandos que no devuelven resultados (INSERT, UPDATE, DELETE)
        internal int ejecutar()
        {
            try
            {
                if (cn.State == ConnectionState.Closed)
                    cn.Open();
                return cmd.ExecuteNonQuery();
            }
            finally
            {
                if (cn.State == ConnectionState.Open)
                    cn.Close();
            }
        }
    }
}
