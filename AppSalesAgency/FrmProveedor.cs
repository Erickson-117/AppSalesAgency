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
    public partial class FrmProveedor : Form
    {
        public FrmProveedor()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int resultado = 0;
            Proveedor proveedor = new Proveedor(txtNit.Text, txtNombre.Text, txtApellidos.Text, txtTelefono.Text, txtPagina.Text);
            resultado = proveedor.GuardarProveedor();
            if (resultado > 0)
            {
                MessageBox.Show("Datos almacenados exitosamente");
                listarDatos();
            }
            else
            {
                MessageBox.Show("Ocurrio un error");
            }
        }

        private void FrmProveedor_Load(object sender, EventArgs e)
        {
            listarDatos();
        }

        private void listarDatos()
        {
            DataTable dtProveedor = new DataTable();
            Proveedor objProveedor = new Proveedor();
            dtProveedor = objProveedor.ListarProveedores();
            //limpiar listview
            listViewProveedores.Items.Clear();

            foreach (DataRow fila in dtProveedor.Rows)
            {
                ListViewItem listItem = new ListViewItem(fila["IdProveedor"].ToString());
                listItem.SubItems.Add(fila["Nit"].ToString());
                listItem.SubItems.Add(fila["Nombre"].ToString());
                listItem.SubItems.Add(fila["Apellidos"].ToString());
                listItem.SubItems.Add(fila["Telefono"].ToString());
                listItem.SubItems.Add(fila["PaginaWeb"].ToString());


                listViewProveedores.Items.Add(listItem);

            }
        }

        private void listViewProveedores_SelectedIndexChanged(object sender, EventArgs e)
        {
            //verificar que el litview tenga datos
            if (listViewProveedores.SelectedItems.Count > 0)
            {
                //obtener la fila seleccionada del listview
                ListViewItem filaSeleccionada = listViewProveedores.SelectedItems[0];
                //obtner el valor de IdCliente y se obtiene por el indice, en este caso 0
                string IdProveedor = filaSeleccionada.SubItems[0].Text;
                //obtner el valor de nit y se obtiene por el indice, en este caso 1
                string nit = filaSeleccionada.SubItems[1].Text;
                //obtner el valor del Nombre del cliente y se obtiene por el indice, en este caso 2
                string nombre = filaSeleccionada.SubItems[2].Text;
                //obtner el valor del Apellidos del cliente y se obtiene por el indice, en este caso 3
                string apellidos = filaSeleccionada.SubItems[3].Text;
                //obtner el valor del Apellidos del cliente y se obtiene por el indice, en este caso 4
                string telefono = filaSeleccionada.SubItems[4].Text;
                //obtner el valor del Apellidos del cliente y se obtiene por el indice, en este caso 5
                string pagina = filaSeleccionada.SubItems[5].Text;
                //asignamos a las cajas de texto correspondientes los datos seleccionados
                txtNit.Text = nit;
                txtNombre.Text = nombre;
                txtApellidos.Text = apellidos;
                txtTelefono.Text = telefono;
                txtPagina.Text = pagina;    
                //para el caso del idProveedor se crea un label con name lblId y le asignamos el valor
                lbId.Text = IdProveedor;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            int resultado = 0;
            Proveedor objProveedor = new Proveedor(int.Parse(lbId.Text), txtNit.Text, txtNombre.Text, txtApellidos.Text, txtTelefono.Text, txtPagina.Text);
            resultado = objProveedor.ActualizarProveedor();
            if (resultado > 0)
            {
                listarDatos();
                MessageBox.Show("Proveedor acutalizado exitosamente");
            }
            else
            {
                MessageBox.Show("El Registro no se actualizó");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int result = 0;
            Proveedor objProveedor = new Proveedor();
            result = objProveedor.EliminarProveedor(int.Parse(lbId.Text));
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
