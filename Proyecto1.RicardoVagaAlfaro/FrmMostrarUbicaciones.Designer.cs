namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmMostrarUbicaciones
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
            grdUbicacion = new DataGridView();
            Marca = new DataGridViewTextBoxColumn();
            Modelo = new DataGridViewTextBoxColumn();
            Anio = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            NombreSucursal = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)grdUbicacion).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(246, 81);
            label2.Name = "label2";
            label2.Size = new Size(237, 20);
            label2.TabIndex = 8;
            label2.Text = "Consulta Vehículos en sucursales";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(213, 9);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 7;
            label1.Text = "AutoMarket";
            // 
            // grdUbicacion
            // 
            grdUbicacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdUbicacion.Columns.AddRange(new DataGridViewColumn[] { Marca, Modelo, Anio, Cantidad, NombreSucursal });
            grdUbicacion.Location = new Point(12, 104);
            grdUbicacion.Name = "grdUbicacion";
            grdUbicacion.RowHeadersWidth = 51;
            grdUbicacion.Size = new Size(776, 334);
            grdUbicacion.TabIndex = 9;
            // 
            // Marca
            // 
            Marca.HeaderText = "Marca";
            Marca.MinimumWidth = 6;
            Marca.Name = "Marca";
            Marca.ReadOnly = true;
            Marca.Width = 125;
            // 
            // Modelo
            // 
            Modelo.HeaderText = "Modelo";
            Modelo.MinimumWidth = 6;
            Modelo.Name = "Modelo";
            Modelo.ReadOnly = true;
            Modelo.Width = 125;
            // 
            // Anio
            // 
            Anio.HeaderText = "Anio";
            Anio.MinimumWidth = 6;
            Anio.Name = "Anio";
            Anio.ReadOnly = true;
            Anio.Width = 125;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.MinimumWidth = 6;
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            Cantidad.Width = 125;
            // 
            // NombreSucursal
            // 
            NombreSucursal.HeaderText = "Sucursal";
            NombreSucursal.MinimumWidth = 6;
            NombreSucursal.Name = "NombreSucursal";
            NombreSucursal.ReadOnly = true;
            NombreSucursal.Width = 125;
            // 
            // FrmMostrarUbicaciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grdUbicacion);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmMostrarUbicaciones";
            Text = "FrmMostrarUbicaciones";
            Load += FrmMostrarUbicaciones_Load;
            ((System.ComponentModel.ISupportInitialize)grdUbicacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private DataGridView grdUbicacion;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Modelo;
        private DataGridViewTextBoxColumn Anio;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn NombreSucursal;
    }
}