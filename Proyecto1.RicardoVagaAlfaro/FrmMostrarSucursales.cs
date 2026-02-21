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
    public partial class FrmMostrarSucursales : Form
    {
        public readonly SucursalesN nSucursal;
        public FrmMostrarSucursales()
        {
            InitializeComponent();
            nSucursal = new SucursalesN();
        }

        private void FrmMostrarSucursales_Load(object sender, EventArgs e)
        {
            grdSucursales.Rows.Clear();
            var sucursales = nSucursal.ListarSucursales();

            string estadoSucursal = "";

            foreach (Sucursal sucursal in sucursales)
            {
                if (sucursal != null && sucursal.EstadoSucursal == true)
                {
                    estadoSucursal = "Activo";
                }
                else if (sucursal != null && sucursal.EstadoSucursal == false)
                {
                    estadoSucursal = "Inactivo";
                }

                if (sucursal != null)
                {
                    grdSucursales.Rows.Add(sucursal.IdSucursal, sucursal.NombreSucursal, sucursal.Direccion, sucursal.Telefono, sucursal.vendedor.NombreCompleto, estadoSucursal);
                }
            }


        }
    }
}
