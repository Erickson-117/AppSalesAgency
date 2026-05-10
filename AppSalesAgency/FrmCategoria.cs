using AppSalesAgency.CapaDatos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppSalesAgency
{
    public partial class FrmCategoria : Form
    {
        public FrmCategoria()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Categoria objCategoria = new Categoria();
            objCategoria.Nombre = txtNombre.Text;
            int resultado = objCategoria.gurdarCategoria();
            if (resultado > 0)
            {
                MessageBox.Show("Categoria guardada");

                listarDatos();
            }
            else
            {
                MessageBox.Show("Ocurrio un error");
            }
        }

        private void FrmCategoria_Load(object sender, EventArgs e)
        {
            listarDatos();
        }

        private void listarDatos()
        {
            DataTable dtcat = new DataTable();
            Categoria objCat = new Categoria();
            dtcat = objCat.ListarCategorias();
            //limpiar listview
            listViewCategorias.Items.Clear();

            foreach (DataRow fila in dtcat.Rows)
            {
                ListViewItem listItem = new ListViewItem(fila["IdCategoria"].ToString());
                listItem.SubItems.Add(fila["Nombre"].ToString());
                listViewCategorias.Items.Add(listItem);

            }
        }

        private void listViewCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            //verificar que el litview tenga datos
            if (listViewCategorias.SelectedItems.Count > 0)
            {
                //obtener la fila seleccionada del listview
                ListViewItem filaSeleccionada = listViewCategorias.SelectedItems[0];
                //obtner el valor de IdCliente y se obtiene por el indice, en este caso 0
                string IdCat = filaSeleccionada.SubItems[0].Text;
                //obtner el valor del Nombre del cliente y se obtiene por el indice, en este caso 2
                string nombre = filaSeleccionada.SubItems[1].Text;
                //asignamos a las cajas de texto correspondientes los datos seleccionados
                txtNombre.Text = nombre;
                //para el caso del idcategoria se crea un label con name lblId y le asignamos el valor
                lbId.Text = IdCat;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            int resultado = 0;
            Categoria objCat = new Categoria(int.Parse(lbId.Text), txtNombre.Text);
            resultado = objCat.ActualizarCategoria();
            if (resultado > 0)
            {
                listarDatos();
                MessageBox.Show("Categoria acutalizada exitosamente");
            }
            else
            {
                MessageBox.Show("El Registro no se actualizó");
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            int result = 0;
            Categoria objCat = new Categoria();
            result = objCat.EliminarCategoria(int.Parse(lbId.Text));
            if (result > 0)
            {
                listarDatos();
                MessageBox.Show("Registro eliminado");

            }
            else
            {
                MessageBox.Show("No se elimino ningún registro");
            }
        }
    }
}
