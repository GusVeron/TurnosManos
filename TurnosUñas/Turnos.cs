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
using Datos;
using NegocioTurnos;


namespace TurnosUñas
{
    public partial class Turnos : Form
    {
        // Atributo lista de turnos inicializada.
        List<Turno> listaTurnos;

        // Metodo Turno por defecto.
        public Turnos()
        {
            InitializeComponent();
            Text = "Turnos";
        }

        // Evento load, que muestra lo que ve el usuario al abrir el programa.
        // Metodo cargar, que carga la lista de turnos en el dgv.
        private void Turnos_Load(object sender, EventArgs e)
        {
            cargar();
            comCampo.Items.Add("Cliente");
            comCampo.Items.Add("Servicio");
            comCampo.Items.Add("Estado");
            comCampo.Items.Add("Fecha");
        }

        private void cargar()
        {
            NegocioTurno negocio = new NegocioTurno();

            try
            {
                listaTurnos = negocio.listar();
                dgvTurnos.DataSource = listaTurnos;
                ocultarColumnas();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        // Evento selectedChanged que muestra la el objeto de la fila actual.
        // Evento ocultar columnas, que oculta los campos innecesaarios para el usuario.
        private void dgvTurnos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTurnos.CurrentRow != null)
            {
                Turno turnoActual = (Turno)dgvTurnos.CurrentRow.DataBoundItem;
            }
        }

        private void ocultarColumnas()
        {
            dgvTurnos.Columns["Id"].Visible = false;
            dgvTurnos.Columns["Observaciones"].Visible = false;
        }

        // Metodo click de los botones para acceder a clientes y servicios.
        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientes clientes = new FormClientes();
            clientes.Show();
            this.Hide();
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            FormServicios servicios = new FormServicios();
            servicios.Show();
            this.Hide();
        }

        // Evento de los botones agregar, modificar y eliminar.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            TurnosAlta alta = new TurnosAlta();
            alta.ShowDialog();
            cargar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Turno seleccionado;
            seleccionado = (Turno)dgvTurnos.CurrentRow.DataBoundItem;

            TurnosAlta modificar = new TurnosAlta(seleccionado);
            modificar.ShowDialog();
            cargar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Turno seleccionado;
            NegocioTurno negocio = new NegocioTurno();

            seleccionado = (Turno)dgvTurnos.CurrentRow.DataBoundItem;
            negocio.eliminar(seleccionado.Id);
            cargar();
        }

        // Validacion del comboBox para la selección de campo y criterio.
        // Metodo del boton buscar por filtrado.
        private void comCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opcion = comCampo.SelectedItem.ToString();

            if (opcion == "Fecha")
            {
                comCriterio.Items.Clear();
                comCriterio.Items.Add("Mayor a");
                comCriterio.Items.Add("Menor a");
                comCriterio.Items.Add("Igual a");
            }
            else
            {
                comCriterio.Items.Clear();
                comCriterio.Items.Add("Comienza con");
                comCriterio.Items.Add("Termina con");
                comCriterio.Items.Add("Contiene");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            NegocioTurno negocio = new NegocioTurno();

            try
            {
                if (validarFiltro())
                {
                    return;
                }

                string campo = comCampo.SelectedItem.ToString();
                string criterio = comCriterio.SelectedItem.ToString();
                string filtro = txtFiltro.Text;

                dgvTurnos.DataSource = negocio.filtrar(campo, criterio, filtro);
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

            if (comCampo.SelectedItem.ToString() == "Fecha")
            {
                if (string.IsNullOrEmpty(txtFiltro.Text))
                {
                    MessageBox.Show("Debes cargar una fecha para filtrar!");
                    return true;
                }

                DateTime fecha;

                if (!DateTime.TryParse(txtFiltro.Text, out fecha))
                {
                    MessageBox.Show("Debes ingresar una fecha válida!");
                    return true;
                }
            }

            return false;
        }

        private void habilitarBotones()
        {
            bool hayRegistros = dgvTurnos.DataSource != null && dgvTurnos.Rows.Count > 0;

            btnModificar.Enabled = hayRegistros;
            btnEliminar.Enabled = hayRegistros;
        }
    }
}
