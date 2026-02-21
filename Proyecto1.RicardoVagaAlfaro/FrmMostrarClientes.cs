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
    public partial class FrmMostrarClientes : Form
    {
        public readonly ClienteN nCliente;
        public FrmMostrarClientes()
        {
            InitializeComponent();
            nCliente = new ClienteN();
        }
        
        private void FrmMostrarClientes_Load(object sender, EventArgs e)
        {
            grdClientes.Rows.Clear();
            var clientes = nCliente.ListarClientes();

            grdClientes.AutoGenerateColumns = false;

            foreach (Cliente cliente in clientes)
            {
                if(cliente != null)
                {
                    grdClientes.Rows.Add(cliente.IdCliente, cliente.Identificacion, cliente.NombreCompleto, cliente.FechaNacimiento, cliente.FechaRegistro);
                }
                
            }

        }
    }
}
