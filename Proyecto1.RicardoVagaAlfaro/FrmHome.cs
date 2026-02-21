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
    public partial class FrmHome : Form
    {
        public FrmHome()
        {
            InitializeComponent();
        }


        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            FrmAgregarCliente frmAgregarCliente = new FrmAgregarCliente();
            frmAgregarCliente.Show();
        }

        private void btnAgregarCategoria_Click(object sender, EventArgs e)
        {
            FrmAgregarCategoría frmAgregarCategoría = new FrmAgregarCategoría();
            frmAgregarCategoría.Show();
        }

        private void btnAgregarVehiculo_Click(object sender, EventArgs e)
        {
            FrmAgregarVehiculo frmAgregarVehiculo = new FrmAgregarVehiculo();
            frmAgregarVehiculo.Show();
        }

        private void btnAgregarVendedor_Click(object sender, EventArgs e)
        {
            FrmAgregarVendedor frmAgregarVendedor = new FrmAgregarVendedor();
            frmAgregarVendedor.Show();
        }

        private void btnAgregarSucursal_Click(object sender, EventArgs e)
        {
            FrmAgregarSucursal frmAgregarSucursal = new FrmAgregarSucursal();
            frmAgregarSucursal.Show();
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            FrmUbicacion frmUbicacion = new FrmUbicacion();
            frmUbicacion.Show();
        }

        private void btnConsultaCliente_Click(object sender, EventArgs e)
        {

            FrmMostrarClientes frmMostrarClientes = new FrmMostrarClientes();
            frmMostrarClientes.Show();
        }

        private void btnConsultaVehiculo_Click(object sender, EventArgs e)
        {
            FrmMostraVehiculos frmMostraVehiculos = new FrmMostraVehiculos();
            frmMostraVehiculos.Show();
        }

        private void btnConsultaCategoria_Click(object sender, EventArgs e)
        {
            FrmMostrarCategorias frmMostrarCategorias = new FrmMostrarCategorias();
            frmMostrarCategorias.Show();
        }

        private void btnConsultaVendedor_Click(object sender, EventArgs e)
        {
            FrmMostrarVendedores frmMostrarVendedores = new FrmMostrarVendedores();
            frmMostrarVendedores.Show();
        }

        private void btnConsultaSucursal_Click(object sender, EventArgs e)
        {

        }
    }
}
