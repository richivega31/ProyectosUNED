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

namespace Proyecto1.RicardoVagaAlfaro
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, FORMULARIO AGREGAR SUCURSAL
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// En este formulario se pueden agregar vehículos a la base de datos, se ingresan los datos del vehículo y se guarda en la base de datos. 
    /// También se pueden limpiar los campos para ingresar un nuevo vehículo. Se utiliza la clase VehiculoN para agregar el vehículo a la base 
    /// de datos y la clase CategoriaN para listar las categorías de vehículos disponibles. En este caso se utiliza un GroupBox para 
    /// seleccionar el estado del vehículo (nuevo o usado) y un ComboBox para seleccionar la categoría del vehículo. El GroupBox devuelve
    /// "N" para nuevo y "U" para usado, lo cual se guarda en la base de datos. Al guardar el vehículo se muestra un mensaje de confirmación y 
    /// se limpian los campos para ingresar un nuevo vehículo.
    /// </summary>
    public partial class FrmAgregarVehiculo : Form
    {
        public FrmAgregarVehiculo()
        {
            InitializeComponent();
        }
        public VehiculoN nVehiculo = new VehiculoN();
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Vehiculo vehiculo = new Vehiculo();
                Random random = new Random();
                vehiculo.IdVehiculo = random.Next(1, 50);
                vehiculo.Marca = txtMarca.Text;
                vehiculo.Modelo = txtModelo.Text;
                vehiculo.Año = (int)numAnio.Value;
                vehiculo.precio = int.Parse(txtPrecio.Text);
                vehiculo.categoria = (CategoriaVehiculo)cbCategoria.SelectedItem;
                if (btnNuevo.Checked)
                {
                    vehiculo.Estado = "N";
                }
                if (btnUsado.Checked)
                {
                    vehiculo.Estado = "U";
                }

                nVehiculo.AgregarVehiculos(vehiculo);
                LimpiarTodo(this);
                txtMarca.Focus();
                MessageBox.Show("El vehículo se ha registrado correctamente.");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            

        }
        private readonly CategoriaN nCategoria = new CategoriaN();

        private void FrmAgregarVehiculo_Load(object sender, EventArgs e)
        {
            
            cbCategoria.Items.Clear();
            btnNuevo.Checked = true;
            var categorias = nCategoria.ListarCategorias();

            for (int i = 0; i < nCategoria.CantidadCategorias(); i++)
            {
                cbCategoria.Items.Add(categorias[i]);
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarTodo(this);
            txtMarca.Focus();
        }
        private void LimpiarTodo(Control contenido)
        {
            foreach (Control control in contenido.Controls)
            {

                if (control is TextBox)
                {
                    control.Text = string.Empty;
                }
                else if (control is RadioButton)
                {
                    ((RadioButton)control).Checked = false;

                }
                else if (control is DateTimePicker)
                {
                    ((DateTimePicker)control).Value = DateTime.Now;
                }
                else if (control is NumericUpDown)
                {
                    ((NumericUpDown)control).Value = 1900;
                }
                else if (control is ComboBox)
                {
                    ((ComboBox)control).SelectedIndex = -1;
                }

            }
        }
    }
}
