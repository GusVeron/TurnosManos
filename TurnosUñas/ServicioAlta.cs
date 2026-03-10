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
    public partial class ServicioAlta : Form
    {
        // Atributo servicio inicializado en null.
        // Metodo servicioAlta por defecto.
        // Sobrecarga del metodo servicioAlta con parametro de tipo servicio.
        private Servicio servicio = null;
        public ServicioAlta()
        {
            InitializeComponent();
            Text = "Agregar Servicio";
        }

        public ServicioAlta(Servicio servicio)
        {
            InitializeComponent();
            this.servicio = servicio;
            Text = "Modificar Servicio";
        }

        // Boton cancelar y boton aceptar.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            NegocioServicio negocio = new NegocioServicio();

            try
            {
                if (servicio == null)
                {
                    servicio = new Servicio();
                }

                servicio.Nombre = txtNombre.Text;
                servicio.DuracionMin = int.Parse(txtDuracion.Text);
                servicio.Precio = decimal.Parse(txtPrecio.Text);

                if (servicio.Id != 0)
                {
                    negocio.modificar(servicio);
                    MessageBox.Show("Modificado exitosamente!");
                }
                else
                {
                    negocio.agregar(servicio);
                    MessageBox.Show("Agregado exitosamente!");
                }

                Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        // Evento alta load.
        private void ServicioAlta_Load(object sender, EventArgs e)
        {
            try
            {
                if (servicio != null)
                {
                    txtNombre.Text = servicio.Nombre;
                    txtDuracion.Text = servicio.DuracionMin.ToString();
                    txtPrecio.Text = servicio.Precio.ToString();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }
    }
}
