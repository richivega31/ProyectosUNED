namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmMostrarSucursales
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            label1 = new Label();
            grdSucursales = new DataGridView();
            IdSucursal = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Direccion = new DataGridViewTextBoxColumn();
            Telefono = new DataGridViewTextBoxColumn();
            VendedorEncargado = new DataGridViewTextBoxColumn();
            Activo = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)grdSucursales).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(301, 90);
            label2.Name = "label2";
            label2.Size = new Size(147, 20);
            label2.TabIndex = 6;
            label2.Text = "Consulta Sucursales";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(219, 18);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 5;
            label1.Text = "AutoMarket";
            // 
            // grdSucursales
            // 
            grdSucursales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdSucursales.Columns.AddRange(new DataGridViewColumn[] { IdSucursal, Nombre, Direccion, Telefono, VendedorEncargado, Activo });
            grdSucursales.Location = new Point(12, 113);
            grdSucursales.Name = "grdSucursales";
            grdSucursales.RowHeadersWidth = 51;
            grdSucursales.Size = new Size(830, 325);
            grdSucursales.TabIndex = 7;
            // 
            // IdSucursal
            // 
            IdSucursal.HeaderText = "ID";
            IdSucursal.MinimumWidth = 6;
            IdSucursal.Name = "IdSucursal";
            IdSucursal.ReadOnly = true;
            IdSucursal.Width = 125;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            Nombre.Width = 125;
            // 
            // Direccion
            // 
            Direccion.HeaderText = "Dirección";
            Direccion.MinimumWidth = 6;
            Direccion.Name = "Direccion";
            Direccion.ReadOnly = true;
            Direccion.Width = 125;
            // 
            // Telefono
            // 
            Telefono.HeaderText = "Teléfono";
            Telefono.MinimumWidth = 6;
            Telefono.Name = "Telefono";
            Telefono.ReadOnly = true;
            Telefono.Width = 125;
            // 
            // VendedorEncargado
            // 
            VendedorEncargado.HeaderText = "Encargado";
            VendedorEncargado.MinimumWidth = 6;
            VendedorEncargado.Name = "VendedorEncargado";
            VendedorEncargado.ReadOnly = true;
            VendedorEncargado.Width = 125;
            // 
            // Activo
            // 
            Activo.HeaderText = "Estado";
            Activo.MinimumWidth = 6;
            Activo.Name = "Activo";
            Activo.ReadOnly = true;
            Activo.Width = 125;
            // 
            // FrmMostrarSucursales
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(854, 450);
            Controls.Add(grdSucursales);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmMostrarSucursales";
            Text = "FrmMostrarSucursales";
            Load += FrmMostrarSucursales_Load;
            ((System.ComponentModel.ISupportInitialize)grdSucursales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private DataGridView grdSucursales;
        private DataGridViewTextBoxColumn IdSucursal;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Direccion;
        private DataGridViewTextBoxColumn Telefono;
        private DataGridViewTextBoxColumn VendedorEncargado;
        private DataGridViewTextBoxColumn Activo;
    }
}