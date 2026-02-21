using Proyecto.Entidades;
using Proyecto.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto1.RicardoVagaAlfaro
{
    public partial class FrmAgregarVendedor : Form
    {
        public VendedorN nVendedor = new VendedorN();
        public FrmAgregarVendedor()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Random random = new Random();

                Vendedor vendedor = new Vendedor();
                vendedor.IdVendedor = random.Next(1, 20);
                vendedor.NombreCompleto = txtNombre.Text;
                vendedor.Identificacion = txtIdentificacion.Text;
                vendedor.FechaNacimiento = DateOnly.FromDateTime(dateNacimiento.Value);
                vendedor.FechaIngreso = DateOnly.FromDateTime(dateIngreso.Value);
                vendedor.Telefono = txtTelefono.Text;

                nVendedor.Agregar(vendedor);

                LimpiarTodo(this);
                txtNombre.Focus();
                MessageBox.Show("Vendedor registrado exitosamente.");

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void LimpiarTodo(Control contenido)
        {
            foreach (Control control in contenido.Controls)
            {

                if (control is TextBox)
                {
                    control.Text = string.Empty;
                }
                else if (control is MaskedTextBox)
                {
                    ((MaskedTextBox)control).Clear();

                }
                else if (control is DateTimePicker)
                {
                    ((DateTimePicker)control).Value = DateTime.Now;
                }

            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarTodo(this);
        }
    }
}
