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
    public partial class ClienteAlta : Form
    {
        // Atributo cliente inicializado en null.
        // Metodo ClienteAlta por defecto.
        // Sobrecarga del metodo ClienteAlta con parametro de tipo Cliente.
        Cliente cliente = null;
        public ClienteAlta()
        {
            InitializeComponent();
            Text = "Agregar Cliente";
        }

        public ClienteAlta(Cliente cliente)
        {
            InitializeComponent();
            this.cliente = cliente;
            Text = "Modificar Cliente";
        }

        // Eventos click de los botones aceptar y cancelar.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            NegocioCliente negocio = new NegocioCliente();

            try
            {
                if (cliente == null)
                {
                    cliente = new Cliente();
                }

                cliente.Nombre = txtNombre.Text;
                cliente.Telefono = txtTelefono.Text;
                cliente.Email = txtEmail.Text;

                if (cliente.Id != 0)
                {
                    negocio.modificar(cliente);
                    MessageBox.Show("Modificado existosamente!");
                }
                else
                {
                    negocio.agregar(cliente);
                    MessageBox.Show("Agregado existosamente!");
                }

                Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        // Evento alta load.
        private void ClienteAlta_Load(object sender, EventArgs e)
        {
            try
            {
                if (cliente != null)
                {
                    txtNombre.Text = cliente.Nombre;
                    txtTelefono.Text = cliente.Telefono;
                    txtEmail.Text = cliente.Email;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
