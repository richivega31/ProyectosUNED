namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmMostraVehiculos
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
            grdVehiculos = new DataGridView();
            IdVehiculo = new DataGridViewTextBoxColumn();
            Categoria = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Modelo = new DataGridViewTextBoxColumn();
            Año = new DataGridViewTextBoxColumn();
            precio = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)grdVehiculos).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(356, 86);
            label2.Name = "label2";
            label2.Size = new Size(140, 20);
            label2.TabIndex = 7;
            label2.Text = "Consulta Vehículos";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(274, 14);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 6;
            label1.Text = "AutoMarket";
            // 
            // grdVehiculos
            // 
            grdVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdVehiculos.Columns.AddRange(new DataGridViewColumn[] { IdVehiculo, Categoria, Marca, Modelo, Año, precio, Estado });
            grdVehiculos.Location = new Point(12, 119);
            grdVehiculos.Name = "grdVehiculos";
            grdVehiculos.RowHeadersWidth = 51;
            grdVehiculos.Size = new Size(955, 319);
            grdVehiculos.TabIndex = 8;
            // 
            // IdVehiculo
            // 
            IdVehiculo.HeaderText = "ID";
            IdVehiculo.MinimumWidth = 6;
            IdVehiculo.Name = "IdVehiculo";
            IdVehiculo.ReadOnly = true;
            IdVehiculo.Width = 125;
            // 
            // Categoria
            // 
            Categoria.HeaderText = "Categoría";
            Categoria.MinimumWidth = 6;
            Categoria.Name = "Categoria";
            Categoria.ReadOnly = true;
            Categoria.Width = 125;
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
            // Año
            // 
            Año.HeaderText = "Año";
            Año.MinimumWidth = 6;
            Año.Name = "Año";
            Año.ReadOnly = true;
            Año.Width = 125;
            // 
            // precio
            // 
            precio.HeaderText = "Precio";
            precio.MinimumWidth = 6;
            precio.Name = "precio";
            precio.ReadOnly = true;
            precio.Width = 125;
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.MinimumWidth = 6;
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            Estado.Width = 125;
            // 
            // FrmMostraVehiculos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(979, 450);
            Controls.Add(grdVehiculos);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmMostraVehiculos";
            Text = "FrmMostraVehiculos";
            Load += FrmMostraVehiculos_Load;
            ((System.ComponentModel.ISupportInitialize)grdVehiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private DataGridView grdVehiculos;
        private DataGridViewTextBoxColumn IdVehiculo;
        private DataGridViewTextBoxColumn Categoria;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Modelo;
        private DataGridViewTextBoxColumn Año;
        private DataGridViewTextBoxColumn precio;
        private DataGridViewTextBoxColumn Estado;
    }
}