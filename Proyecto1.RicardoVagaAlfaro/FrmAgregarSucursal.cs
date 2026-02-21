using Proyecto.AccesoDatos;
using Proyecto.Entidades;
using Proyecto.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Proyecto1.RicardoVagaAlfaro
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, FORMULARIO AGREGAR SUCURSAL
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// En este formulario se pueden agregar nuevas sucursales a la base de datos. El formulario incluye campos para ingresar el nombre de la sucursal,
    /// Dirección, Teléfono, el encargado de la sucursal y el estado de la misma. Al hacer click en guardar, se crea un nuevo objeto de tipo Sucursal, 
    /// se le asigna un ID aleatorio entre 1 y 5, que son la cantidad de registros permitida por el arreglo, y se recogen los datos ingresados en los 
    /// campos correspondientes. También se incluye en la carga del formulario, un método  "https://www.youtube.com/watch?v=nAFKF8gRK5Y" Link de referncia de donde se toma el método para limpiar los campos 
    /// del formulario. 
    /// </summary>
    public partial class FrmAgregarSucursal : Form
    {
        public FrmAgregarSucursal()
        {
            InitializeComponent();
        }

        public SucursalesN nSucursales = new SucursalesN();

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Random random = new Random();
                Sucursal sucursal = new Sucursal();
                sucursal.IdSucursal = random.Next(1, 5);
                sucursal.NombreSucursal = txtNombre.Text;
                sucursal.Direccion = txtDireccion.Text;
                sucursal.Telefono = txtTelefono.Text;
                sucursal.vendedor = (Vendedor)cbEncargado.SelectedItem;
                if (btnActivo.Checked)
                {
                    sucursal.EstadoSucursal = true;
                }

                if (btnInactivo.Checked)
                {
                    sucursal.EstadoSucursal = false;
                }

                nSucursales.AgregarSucursal(sucursal);
                txtNombre.Focus();
                MessageBox.Show("Sucursal registrada exitosamente.");
                LimpiarTodo(this);


            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }
        }
        private readonly VendedorN nVendedor = new VendedorN();

        private void FrmAgregarSucursal_Load(object sender, EventArgs e)
        {
            cbEncargado.Items.Clear();
            var vendedor = nVendedor.ListarVendedores();

            for (int i = 0; i < nVendedor.Ca; i++)
            {
                cbEncargado.Items.Add(vendedor[i]);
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
                else if (control is RadioButton)
                {
                    ((RadioButton)control).Checked = false;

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
            txtNombre.Focus();
        }
    }
}
