using Microsoft.Data.SqlClient;
using System.Data;
namespace LoginPractica.Database
{
    public class Conexion
    {
        SqlConnection cn = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        SqlCommandBuilder cb = null;

        public Conexion(string sql)
        {
            cn = new SqlConnection(sql);
            cmd = new SqlCommand("", cn);
            da = new SqlDataAdapter(cmd);
            cb = new SqlCommandBuilder(da);
        }

        internal void Setencia(string sql)
        {
            cmd.CommandText = sql;
            cmd.Parameters.Clear();
        }

        internal DataTable getDatatable()
        {
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        internal void AgregarParametro(object valor)
        {
            if (cmd == null)
                cmd = new SqlCommand();

            string paramName = "@p" + cmd.Parameters.Count;
            cmd.Parameters.AddWithValue(paramName, valor ?? DBNull.Value);
        }
    }
}
