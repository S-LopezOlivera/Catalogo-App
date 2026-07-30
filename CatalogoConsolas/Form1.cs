using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Dominio;
using Neegocio;

namespace CatalogoConsolas
{
    public partial class Form1 : Form
    {
        private List<Articulo> listaArticulo;
        public Form1()
        {
            InitializeComponent();
        }

        private void frmArticulo_Load(object sender, EventArgs e)  //CARGAR el FORM1, ojo con el nombre 
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            listaArticulo = negocio.Listar();  
            dgvArticulos.DataSource = listaArticulo;
            CargarImagen(listaArticulo[0].UrlImagen); 


        }

        private void pbxArticulo_Click(object sender, EventArgs e)
        {
            Articulo Seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
            CargarImagen(Seleccionado.UrlImagen);
        }

        private void CargarImagen(string imagen)
        {
            try { 
                pbxArticulo.Load(imagen);
            }
            catch(Exception) 
            {
                pbxArticulo.Load("https://cdn.pixabay.com/photo/2016/02/10/21/59/landscape-1192669_1280.jpg");
            }
        }
    }
}
