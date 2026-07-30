using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neegocio
{
    public class AccesoDatos
    {
        private SqlConnection Conexion;    //atributos p conectar a la bbd
        private SqlCommand Comando;
        private SqlDataReader lector;

        public SqlDataReader Lector  //un getter p poder tomar el valor de lector q es un atributo privado
        {
            get { return lector; }
        }

        public AccesoDatos()
        {
            Conexion = new SqlConnection("server=.\\SQLEXPRESS; database = CATALOGO_DB; integrated security=true");
            Comando = new SqlCommand();
        }

     
       public void setearConsulta( string Consulta)
        {
            Comando.CommandType = System.Data.CommandType.Text;
            Comando.CommandText = Consulta;
        }

        public void ejecutarLectura()
        {
            Comando.Connection = Conexion;

            try
            {
                Conexion.Open();
                lector = Comando.ExecuteReader();
            }
            catch (Exception ex) {
                throw ex;
        }
    }

        public void cerrarConexion()
        {
            if (lector != null)
                lector.Close();
            Conexion.Close();
        }
}
}
