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
    public partial class FrmUbicacion : Form
    {
        public FrmUbicacion()
        {
            InitializeComponent();
        }

        public VehiculoxSucursalN nUbicacion = new VehiculoxSucursalN();

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                VehiculoXSucursal vehiculoXSucursal = new VehiculoXSucursal();

                vehiculoXSucursal.vehiculo = (Vehiculo)cbVehiculo.SelectedItem;

                vehiculoXSucursal.sucursal = (Sucursal)cbSucursal.SelectedItem;

                vehiculoXSucursal.Cantidad = (int)numCantidad.Value;

                nUbicacion.AgregarUbicacion(vehiculoXSucursal);
                MessageBox.Show("El vehículo fue asignado a la sucursal satisfactoriamente.");
                LimpiarTodo(this);


            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private readonly SucursalesN nSucursales = new SucursalesN();
        private readonly VehiculoN nVehiculos = new VehiculoN();
        private void FrmUbicacion_Load(object sender, EventArgs e)
        {
            cbSucursal.Items.Clear();
            cbVehiculo.Items.Clear();

            var sucurales = nSucursales.ListarSucursales();
            

            for (int i = 0; i < nSucursales.CantidadSucursales(); i++)
            {
                cbSucursal.Items.Add(sucurales[i]);
            }

            var vehiculos = nVehiculos.ListarVehiculos();

            for (int i = 0; i < nVehiculos.CantidadVehiculos() ;i++)
            {
                cbVehiculo.Items.Add(vehiculos[i]);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarTodo(this);
        }

        private void LimpiarTodo(Control contenido)
        {
            foreach (Control control in contenido.Controls)
            {

                if (control is NumericUpDown)
                {
                    ((NumericUpDown)control).Value = 1;
                }
                else if (control is ComboBox)
                {
                    ((ComboBox)control).SelectedIndex = -1;
                }

            }
        }
    }
}
