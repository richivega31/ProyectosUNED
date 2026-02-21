namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmMostrarVendedores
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
            grdVendedores = new DataGridView();
            IdVendedor = new DataGridViewTextBoxColumn();
            Identificacion = new DataGridViewTextBoxColumn();
            NombreCompleto = new DataGridViewTextBoxColumn();
            FechaNacimiento = new DataGridViewTextBoxColumn();
            FechaIngreso = new DataGridViewTextBoxColumn();
            Telefono = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)grdVendedores).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(321, 97);
            label2.Name = "label2";
            label2.Size = new Size(156, 20);
            label2.TabIndex = 11;
            label2.Text = "Consulta Vendedores";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(239, 25);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 10;
            label1.Text = "AutoMarket";
            // 
            // grdVendedores
            // 
            grdVendedores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdVendedores.Columns.AddRange(new DataGridViewColumn[] { IdVendedor, Identificacion, NombreCompleto, FechaNacimiento, FechaIngreso, Telefono });
            grdVendedores.Location = new Point(1, 120);
            grdVendedores.Name = "grdVendedores";
            grdVendedores.RowHeadersWidth = 51;
            grdVendedores.Size = new Size(818, 318);
            grdVendedores.TabIndex = 12;
            // 
            // IdVendedor
            // 
            IdVendedor.HeaderText = "ID";
            IdVendedor.MinimumWidth = 6;
            IdVendedor.Name = "IdVendedor";
            IdVendedor.ReadOnly = true;
            IdVendedor.Width = 125;
            // 
            // Identificacion
            // 
            Identificacion.HeaderText = "Identificación";
            Identificacion.MinimumWidth = 6;
            Identificacion.Name = "Identificacion";
            Identificacion.ReadOnly = true;
            Identificacion.Width = 125;
            // 
            // NombreCompleto
            // 
            NombreCompleto.HeaderText = "Nombre";
            NombreCompleto.MinimumWidth = 6;
            NombreCompleto.Name = "NombreCompleto";
            NombreCompleto.ReadOnly = true;
            NombreCompleto.Width = 125;
            // 
            // FechaNacimiento
            // 
            FechaNacimiento.HeaderText = "Fecha de Nacimiento";
            FechaNacimiento.MinimumWidth = 6;
            FechaNacimiento.Name = "FechaNacimiento";
            FechaNacimiento.ReadOnly = true;
            FechaNacimiento.Width = 125;
            // 
            // FechaIngreso
            // 
            FechaIngreso.HeaderText = "Fecha de Ingreso";
            FechaIngreso.MinimumWidth = 6;
            FechaIngreso.Name = "FechaIngreso";
            FechaIngreso.ReadOnly = true;
            FechaIngreso.Width = 125;
            // 
            // Telefono
            // 
            Telefono.HeaderText = "Teléfono";
            Telefono.MinimumWidth = 6;
            Telefono.Name = "Telefono";
            Telefono.ReadOnly = true;
            Telefono.Width = 125;
            // 
            // FrmMostrarVendedores
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(831, 450);
            Controls.Add(grdVendedores);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmMostrarVendedores";
            Text = "FrmMostrarVendedores";
            Load += FrmMostrarVendedores_Load;
            ((System.ComponentModel.ISupportInitialize)grdVendedores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private DataGridView grdVendedores;
        private DataGridViewTextBoxColumn IdVendedor;
        private DataGridViewTextBoxColumn Identificacion;
        private DataGridViewTextBoxColumn NombreCompleto;
        private DataGridViewTextBoxColumn FechaNacimiento;
        private DataGridViewTextBoxColumn FechaIngreso;
        private DataGridViewTextBoxColumn Telefono;
    }
}