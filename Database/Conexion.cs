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

        internal void Setencia(string sql)
        {
            cmd.CommandText = sql;
            cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
        }

        internal DataTable getDatatable()
        {
            DataTable dt = new DataTable();
            da.SelectCommand = cmd;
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

        internal void ejecutar()
        {
            try
            {
                if (cn.State == ConnectionState.Closed)
                    cn.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                if (cn.State == ConnectionState.Open)
                    cn.Close();
            }
        }
    }
}
