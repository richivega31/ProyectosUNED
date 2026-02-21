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
    public partial class FrmMostraVehiculos : Form
    {

        public readonly VehiculoN nVehiculo;
        public FrmMostraVehiculos()
        {
            InitializeComponent();
            nVehiculo = new VehiculoN();
        }

        private void FrmMostraVehiculos_Load(object sender, EventArgs e)
        {
            grdVehiculos.Rows.Clear();

            var vehiculos = nVehiculo.ListarVehiculos();
            grdVehiculos.AutoGenerateColumns = false;

            foreach (Vehiculo vehiculo in vehiculos)
            {
                if (vehiculo != null)
                {
                    grdVehiculos.Rows.Add(vehiculo.IdVehiculo, vehiculo.categoria, vehiculo.Marca, vehiculo.Modelo, vehiculo.Año, vehiculo.precio);
                }
            }

        }
    }
}
