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
    public partial class FormServicios : Form
    {
        // Atributo lista de servivios.
        // Metodo formServicios por defecto.
        List<Servicio> listaServicios;
        public FormServicios()
        {
            InitializeComponent();
            Text = "Servicios";
        }

        // Evento load.
        // Metodo cargar.
        // Metodo ocultar columnas.
        private void FormServicios_Load(object sender, EventArgs e)
        {
            cargar();
            comCampo.Items.Add("Nombre");
            comCampo.Items.Add("Precio");
        }

        private void cargar()
        {
            NegocioServicio negocio = new NegocioServicio();

            try
            {
                listaServicios = negocio.listar();
                dgvServicios.DataSource = listaServicios;
                ocultarColumnas();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void ocultarColumnas()
        {
            dgvServicios.Columns["Id"].Visible = false;
            dgvServicios.Columns["Activo"].Visible = false;
        }

        // Eventos click para los botones turnos y clientes.
        private void btnTurnos_Click(object sender, EventArgs e)
        {
            Turnos turno = new Turnos();
            turno.Show();
            this.Close();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientes clientes = new FormClientes();
            clientes.Show();
            this.Hide();
        }

        // Eventos click de los botones eliminar, modificar y agregar.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ServicioAlta alta = new ServicioAlta();
            alta.ShowDialog();
            cargar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Servicio seleccionado;
            seleccionado = (Servicio)dgvServicios.CurrentRow.DataBoundItem;

            ServicioAlta modificar = new ServicioAlta(seleccionado);
            modificar.ShowDialog();
            cargar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Servicio seleccionado;
            NegocioServicio negocio = new NegocioServicio();

            seleccionado = (Servicio)dgvServicios.CurrentRow.DataBoundItem;
            negocio.eliminar(seleccionado.Id);
            cargar();
        }

        // Validacion del comboBox para la selección de campo y criterio.
        // Metodo del boton buscar por filtrado.
        private void comCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opcion = comCampo.SelectedItem.ToString();

            if (opcion == "Nombre")
            {
                comCriterio.Items.Clear();
                comCriterio.Items.Add("Comienza con");
                comCriterio.Items.Add("Termina con");
                comCriterio.Items.Add("Contiene");
            }
            else
            {
                comCriterio.Items.Clear();
                comCriterio.Items.Add("Mayor a");
                comCriterio.Items.Add("Menor a");
                comCriterio.Items.Add("Igual a");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            NegocioServicio negocio = new NegocioServicio();

            try
            {
                if (validarFiltro())
                {
                    return;
                }

                string campo = comCampo.SelectedItem.ToString();
                string criterio = comCriterio.SelectedItem.ToString();
                string filtro = txtFiltro.Text;

                dgvServicios.DataSource = negocio.filtrar(campo, criterio, filtro);
                habilitarBotones();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        // Validaciones pertinentes.
        private bool validarFiltro()
        {

            if (comCampo.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor, seleccione el campo para filtrar!");
                return true;
            }
            if (comCriterio.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor, seleccione el criterio para filtrar!");
                return true;
            }

            if (comCampo.SelectedItem.ToString() == "Precio")
            {
                if (string.IsNullOrEmpty(txtFiltro.Text))
                {
                    MessageBox.Show("Debes cargar el filtro para numericos!");
                    return true;
                }

                if (!(soloNumeros(txtFiltro.Text)))
                {
                    MessageBox.Show("Solo numeros para filtar, por un campo numerico!");
                    return true;
                }
            }

            return false;
        }

        private bool soloNumeros(string cadena)
        {
            foreach (char caracter in cadena)
            {
                if ((!char.IsNumber(caracter)))
                {
                    return false;
                }
            }

            return true;
        }

        private void habilitarBotones()
        {
            bool hayRegistros = dgvServicios.DataSource != null && dgvServicios.Rows.Count > 0;

            btnModificar.Enabled = hayRegistros;
            btnEliminar.Enabled = hayRegistros;
        }
    }
}
