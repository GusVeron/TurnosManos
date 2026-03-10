using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DominioTurnos;
using NegocioTurnos;
using Datos;

namespace TurnosUñas
{
    public partial class FormClientes : Form
    {
        // Atributo de tipo lista de clientes.
        // Metodo formClientes por defecto.
        List<Cliente> listaClientes;
        public FormClientes()
        {
            InitializeComponent();
            Text = "Clientes";
        }

        // Evento load.
        // Metodo cargar.
        // Metodo ocultar columnas.
        private void FormClientes_Load(object sender, EventArgs e)
        {
            cargar();
        }

        private void cargar()
        {
            NegocioCliente negocio = new NegocioCliente();

            try
            {
                listaClientes = negocio.listar();
                dgvClientes.DataSource = listaClientes;
                ocultarColumnas();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void ocultarColumnas()
        {
            dgvClientes.Columns["Id"].Visible = false;
            dgvClientes.Columns["Observaciones"].Visible = false;
            dgvClientes.Columns["Activo"].Visible = false;
        }

        // Eventos click para los botones turnos y servicios.
        private void btnTurnos_Click(object sender, EventArgs e)
        {
            Turnos turno = new Turnos();
            turno.Show();
            this.Close();
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            FormServicios servicios = new FormServicios();
            servicios.Show();
            this.Close();
        }

        // Eventos click de los botones agregar, modificar y eliminar.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ClienteAlta alta = new ClienteAlta();
            alta.ShowDialog();
            cargar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Cliente seleccionado;
            seleccionado = (Cliente)dgvClientes.CurrentRow.DataBoundItem;

            ClienteAlta modificar = new ClienteAlta(seleccionado);
            modificar.ShowDialog();
            cargar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Cliente seleccionado;
            NegocioCliente negocio = new NegocioCliente();

            try
            {
                seleccionado = (Cliente)dgvClientes.CurrentRow.DataBoundItem;
                negocio.eliminar(seleccionado.Id);
                cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            NegocioCliente negocio = new NegocioCliente();
            dgvClientes.DataSource = negocio.filtrar(txtFiltro.Text);
        }
    }
}
