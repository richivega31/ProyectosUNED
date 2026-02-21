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
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, FORMULARIO AGREGAR CATEGORÍA DE VEHÍCULO
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// Este formulario se encarga de agregar una nueva categoría de vehículo a la base de datos. El formulario incluye dos textBox para agregar 
    /// la categoría y la descripción de la misma. Además, se incluye un botón para guardar los datos ingresados y otro para limpiar los campos. 
    /// Al hacer click en guardar, crea un nuevo objeto de tipo CategoríaVehículo, asígna un ID aleatorio entre 1 y 20, que son la cantidad 
    /// de registros permitida por el arreglo, y recoge los datos ingresados en los textBox. "https://www.youtube.com/watch?v=nAFKF8gRK5Y" Link 
    /// de referncia de donde se toma el método para limpiar los campos del formulario. 
    /// </summary>
    public partial class FrmAgregarCategoría : Form
    {
        public FrmAgregarCategoría()
        {
            InitializeComponent();
        }
        public CategoriaN nCategoria = new CategoriaN();
        

        private void FrmAgregarCategoría_Load(object sender, EventArgs e)
        {

        }
        public int idActual = 0;
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                
                CategoriaVehiculo categoria = new CategoriaVehiculo();
                Random random = new Random();
                    idActual = random.Next(1, 20); // Genera un número aleatorio entre 1 y 20
                categoria.IdCategoria = idActual; 
                categoria.NombreCategoria = txtNombre.Text;
                categoria.Descripcion = txtDescripcion.Text;

                nCategoria.AgregarCategoria(categoria);
                MessageBox.Show("Categoría registrada exitosamente.");
                LimpiarTodo(this);
                txtNombre.Focus();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarTodo(this);
            txtNombre.Focus();
        }

        private void LimpiarTodo(Control contenido)
        {
            foreach (Control control in contenido.Controls)
            {

                if (control is TextBox)
                {
                    control.Text = string.Empty;
                }

            }
        }
    }
}
