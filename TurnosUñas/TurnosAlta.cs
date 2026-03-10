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
    public partial class TurnosAlta : Form
    {
        // Atributo turno inicializado en null.
        // Metodo turnosAlta por defecto.
        // Sobrecarga del metodo turnosAlta con parametro de tipo turno.
        private Turno nuevoTurno = null;
        public TurnosAlta()
        {
            InitializeComponent();
            Text = "Agendar Turno";
        }

        public TurnosAlta(Turno turno)
        {
            InitializeComponent();
            this.nuevoTurno = turno;
            Text = "Modificar Pokemon";
        }

        // Evento alta load.
        private void TurnosAlta_Load(object sender, EventArgs e)
        {
            NegocioCliente negocioCliente = new NegocioCliente();
            NegocioServicio negocioServicio = new NegocioServicio();
            try
            {
                cmbCliente.DataSource = negocioCliente.listar();
                cmbCliente.ValueMember = "Id";
                cmbCliente.DisplayMember = "Nombre";
                cmbServicio.DataSource = negocioServicio.listar();
                cmbServicio.ValueMember = "Id";
                cmbServicio.DisplayMember = "Nombre";

                if (nuevoTurno != null)
                {
                    dtpFecha.Text = nuevoTurno.Fecha.ToString();
                    txtInicio.Text = nuevoTurno.HoraInicio.ToString();
                    txtFin.Text = nuevoTurno.HoraFin.ToString();
                    txtEstado.Text = nuevoTurno.Estado;
                    cmbCliente.SelectedValue = nuevoTurno.Cliente.Id;
                    cmbServicio.SelectedValue = nuevoTurno.Servicio.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // Boton cancelar y boton aceptar.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            NegocioTurno negocio = new NegocioTurno();
            try
            {
                if (nuevoTurno == null)
                {
                    nuevoTurno = new Turno();
                }

                nuevoTurno.Fecha = dtpFecha.Value.Date;
                nuevoTurno.HoraInicio = TimeSpan.Parse(txtInicio.Text);
                nuevoTurno.HoraFin = TimeSpan.Parse(txtFin.Text);
                nuevoTurno.Estado = txtEstado.Text;
                nuevoTurno.Cliente = (Cliente)cmbCliente.SelectedItem;
                nuevoTurno.Servicio = (Servicio)cmbServicio.SelectedItem;

                if (nuevoTurno.Id != 0)
                {
                    negocio.modificar(nuevoTurno);
                    MessageBox.Show("Modificado exitosamente!");
                }
                else
                {
                    negocio.agregar(nuevoTurno);
                    MessageBox.Show("Agregado exitosamente!");
                }

                Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }
    }
}
