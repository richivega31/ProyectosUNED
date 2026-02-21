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

    /// <summary>
    /// 
    /// </summary>
    public partial class FrmMostrarUbicaciones : Form
    {
        public readonly VehiculoxSucursalN nUbicacion;
        public FrmMostrarUbicaciones()
        {
            InitializeComponent();
            nUbicacion = new VehiculoxSucursalN();
        }

        private void FrmMostrarUbicaciones_Load(object sender, EventArgs e)
        {
            grdUbicacion.Rows.Clear();
            var ubicaciones = nUbicacion.ListarUbicaciones();

            foreach (VehiculoXSucursal ubicacion in ubicaciones)
            {
                if (ubicacion != null)
                {
                    grdUbicacion.Rows.Add(ubicacion.vehiculo.Marca, ubicacion.vehiculo.Modelo, ubicacion.vehiculo.Año, ubicacion.Cantidad, ubicacion.sucursal.NombreSucursal);
                }
            }
        }
    }
}
