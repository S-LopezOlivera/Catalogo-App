using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dominio;

namespace Neegocio
{
    public class ArticuloNegocio
    {
        public List<Articulo> Listar() 
            {
            List<Articulo> lista = new List<Articulo>();
            AccesoDatos Datos = new AccesoDatos();

                try
                {
                Datos.setearConsulta("select A.Nombre, A.Descripcion, A.UrlImagen, A.Precio, C.Descripcion from ARTICULOS A, CATEGORIAS C where A.IdCategoria = C.Id");
                Datos.ejecutarLectura();

                while (Datos.Lector.Read())
                {
                    {
                        Articulo aux = new Articulo();
                        aux.Nombre = (string)Datos.Lector["Nombre"];
                        aux.Descripcion = (string)Datos.Lector["Descripcion"];
                        aux.UrlImagen = (string)Datos.Lector["UrlImagen"];
                        aux.Precio = (decimal)Datos.Lector["Precio"];

                        lista.Add(aux);
                    }
                    
                    
                   

                }
            }

            catch (Exception ex) 
                {
                    throw ex;
                }

            finally
            {
                Datos.cerrarConexion();
            }

            return lista;

        } }
    }

