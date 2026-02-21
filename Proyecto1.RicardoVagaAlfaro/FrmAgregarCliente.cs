using Proyecto.Entidades;
using Proyecto.Negocio;

namespace Proyecto1.RicardoVagaAlfaro
{
    /* UNED I CUATRIMESTRE 
* PROYECTO 1: PROGRAMA DE VENTA DE AUTOS AUTOMARKET, FORMULARIO AGREGAR CLIENTE
* ESTUDIANTE: RICARDO VEGA ALFARO
* FECHA:14/02/2026
* 
*/
    /// <summary>
    /// En este formulario se pueden agregar nuevos clientes a la base de datos. El formulario incluye campos para ingresar la identificación, 
    /// el nombre completo, la fecha de nacimiento, la fecha de registro y el estado del cliente. Al hacer click en guardar, se crea un nuevo 
    /// objeto de tipo Cliente, se le asigna un ID aleatorio entre 1 y 5, que son la cantidad de registros permitida por el arreglo, y se recogen 
    /// los datos ingresados en los campos correspondientes. "https://www.youtube.com/watch?v=nAFKF8gRK5Y" Link de referncia de donde se toma el 
    /// método para limpiar los campos del formulario. "https://www.youtube.com/watch?v=OkNZxK2VIeI" Link de referencia para el uso del MaskedTextBox 
    /// para el campo de identificación, que solo permite ingresar números.
    /// </summary>
    public partial class FrmAgregarCliente : Form
    {
        public ClienteN nCliente = new ClienteN();
        public FrmAgregarCliente()
        {
            InitializeComponent();
        }

        private void FrmAgregarCliente_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            try
            {
                Random random = new Random();
                Cliente cliente = new Cliente();
                cliente.IdCliente = random.Next(1, 5);
                cliente.Identificacion = txtIdentificacion.Text;
                cliente.NombreCompleto = txtNombre.Text;
                cliente.FechaNacimiento = DateOnly.FromDateTime(dateNacimiento.Value);
                cliente.FechaRegistro = DateOnly.FromDateTime(dateRegistro.Value);

                if (btnActivo.Checked)
                {
                    cliente.EstadoCliente = true;
                }

                if (btnInactivo.Checked)
                {
                    cliente.EstadoCliente = false;
                }

                nCliente.Agregar(cliente);
                txtNombre.Focus();
                MessageBox.Show("Cliente registrado exitosamente.");
                LimpiarTodo(this);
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

                if ( control is TextBox)
                {
                    control.Text = string.Empty ;  
                }else if (control is MaskedTextBox)
                {
                    ((MaskedTextBox)control).Clear();   

                }else if (control is RadioButton)
                {
                    ((RadioButton)control).Checked = false ;

                }else if ( control is DateTimePicker) 
                {
                    ((DateTimePicker)control).Value = DateTime.Now; 
                }

            }
        }
    }
}
