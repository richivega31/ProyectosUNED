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
    public partial class FrmMostrarVendedores : Form
    {
        public readonly VendedorN nVendedor;
        public FrmMostrarVendedores()
        {
            InitializeComponent();
            nVendedor = new VendedorN();
        }

        private void FrmMostrarVendedores_Load(object sender, EventArgs e)
        {
            grdVendedores.Rows.Clear();

            var vendedores = nVendedor.ListarVendedores();
            grdVendedores.AutoGenerateColumns = false;

            foreach (Vendedor vendedor in vendedores)
            {
                if (vendedor != null)
                {
                    grdVendedores.Rows.Add(vendedor.IdVendedor, vendedor.Identificacion, vendedor.NombreCompleto, vendedor.FechaNacimiento, vendedor.FechaIngreso, vendedor.Telefono);
                }
            }

        }        
    }
}
