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
    public partial class FrmMostrarCategorias : Form
    {
        public readonly CategoriaN nCategoria;
        public FrmMostrarCategorias()
        {
            InitializeComponent();
            nCategoria = new CategoriaN();
        }

        private void FrmMostrarCategorias_Load(object sender, EventArgs e)
        {
            grdCategorias.Rows.Clear();
            var categorias = nCategoria.ListarCategorias();
            grdCategorias.AutoGenerateColumns = false;
            foreach (CategoriaVehiculo categoria in categorias)
            {
                if (categoria != null)
                {
                    grdCategorias.Rows.Add(categoria.IdCategoria, categoria.NombreCategoria, categoria.Descripcion);
                }

            }
        }
    }
}
