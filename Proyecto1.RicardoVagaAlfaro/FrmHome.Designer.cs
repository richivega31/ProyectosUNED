namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmHome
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
            label1 = new Label();
            btnAgregarCliente = new Button();
            label2 = new Label();
            btnAgregarVehiculo = new Button();
            btnAgregarVendedor = new Button();
            btnAgregarSucursal = new Button();
            btnAsignar = new Button();
            label3 = new Label();
            btnConsultaUbicacion = new Button();
            btnConsultaSucursal = new Button();
            btnConsultaVendedor = new Button();
            btnConsultaVehiculo = new Button();
            btnConsultaCliente = new Button();
            btnAgregarCategoria = new Button();
            btnConsultaCategoria = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(225, 9);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 0;
            label1.Text = "AutoMarket";
            // 
            // btnAgregarCliente
            // 
            btnAgregarCliente.Location = new Point(36, 128);
            btnAgregarCliente.Name = "btnAgregarCliente";
            btnAgregarCliente.Size = new Size(206, 45);
            btnAgregarCliente.TabIndex = 1;
            btnAgregarCliente.Text = "Agregar Cliente";
            btnAgregarCliente.UseVisualStyleBackColor = true;
            btnAgregarCliente.Click += btnAgregarCliente_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(107, 105);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 2;
            label2.Text = "Registros";
            // 
            // btnAgregarVehiculo
            // 
            btnAgregarVehiculo.Location = new Point(36, 230);
            btnAgregarVehiculo.Name = "btnAgregarVehiculo";
            btnAgregarVehiculo.Size = new Size(206, 45);
            btnAgregarVehiculo.TabIndex = 3;
            btnAgregarVehiculo.Text = "Agregar Vehículo";
            btnAgregarVehiculo.UseVisualStyleBackColor = true;
            btnAgregarVehiculo.Click += btnAgregarVehiculo_Click;
            // 
            // btnAgregarVendedor
            // 
            btnAgregarVendedor.Location = new Point(36, 281);
            btnAgregarVendedor.Name = "btnAgregarVendedor";
            btnAgregarVendedor.Size = new Size(206, 45);
            btnAgregarVendedor.TabIndex = 4;
            btnAgregarVendedor.Text = "Agregar Vendedor";
            btnAgregarVendedor.UseVisualStyleBackColor = true;
            btnAgregarVendedor.Click += btnAgregarVendedor_Click;
            // 
            // btnAgregarSucursal
            // 
            btnAgregarSucursal.Location = new Point(36, 332);
            btnAgregarSucursal.Name = "btnAgregarSucursal";
            btnAgregarSucursal.Size = new Size(206, 45);
            btnAgregarSucursal.TabIndex = 5;
            btnAgregarSucursal.Text = "Agregar Sucursal";
            btnAgregarSucursal.UseVisualStyleBackColor = true;
            btnAgregarSucursal.Click += btnAgregarSucursal_Click;
            // 
            // btnAsignar
            // 
            btnAsignar.Location = new Point(36, 383);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(206, 45);
            btnAsignar.TabIndex = 6;
            btnAsignar.Text = "Asignar Vehículo a Sucursal";
            btnAsignar.UseVisualStyleBackColor = true;
            btnAsignar.Click += btnAsignar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(536, 96);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 7;
            label3.Text = "Consultas";
            // 
            // btnConsultaUbicacion
            // 
            btnConsultaUbicacion.Location = new Point(455, 374);
            btnConsultaUbicacion.Name = "btnConsultaUbicacion";
            btnConsultaUbicacion.Size = new Size(236, 45);
            btnConsultaUbicacion.TabIndex = 12;
            btnConsultaUbicacion.Text = "Consultar Vehículos por Sucursal";
            btnConsultaUbicacion.UseVisualStyleBackColor = true;
            // 
            // btnConsultaSucursal
            // 
            btnConsultaSucursal.Location = new Point(455, 323);
            btnConsultaSucursal.Name = "btnConsultaSucursal";
            btnConsultaSucursal.Size = new Size(236, 45);
            btnConsultaSucursal.TabIndex = 11;
            btnConsultaSucursal.Text = "Consultar Sucursal";
            btnConsultaSucursal.UseVisualStyleBackColor = true;
            // 
            // btnConsultaVendedor
            // 
            btnConsultaVendedor.Location = new Point(455, 272);
            btnConsultaVendedor.Name = "btnConsultaVendedor";
            btnConsultaVendedor.Size = new Size(236, 45);
            btnConsultaVendedor.TabIndex = 10;
            btnConsultaVendedor.Text = "Consultar Vendedor";
            btnConsultaVendedor.UseVisualStyleBackColor = true;
            btnConsultaVendedor.Click += btnConsultaVendedor_Click;
            // 
            // btnConsultaVehiculo
            // 
            btnConsultaVehiculo.Location = new Point(455, 170);
            btnConsultaVehiculo.Name = "btnConsultaVehiculo";
            btnConsultaVehiculo.Size = new Size(236, 45);
            btnConsultaVehiculo.TabIndex = 9;
            btnConsultaVehiculo.Text = "Consultar Vehículo";
            btnConsultaVehiculo.UseVisualStyleBackColor = true;
            btnConsultaVehiculo.Click += btnConsultaVehiculo_Click;
            // 
            // btnConsultaCliente
            // 
            btnConsultaCliente.Location = new Point(455, 119);
            btnConsultaCliente.Name = "btnConsultaCliente";
            btnConsultaCliente.Size = new Size(236, 45);
            btnConsultaCliente.TabIndex = 8;
            btnConsultaCliente.Text = "Consultar Cliente";
            btnConsultaCliente.UseVisualStyleBackColor = true;
            btnConsultaCliente.Click += btnConsultaCliente_Click;
            // 
            // btnAgregarCategoria
            // 
            btnAgregarCategoria.Location = new Point(36, 179);
            btnAgregarCategoria.Name = "btnAgregarCategoria";
            btnAgregarCategoria.Size = new Size(206, 45);
            btnAgregarCategoria.TabIndex = 13;
            btnAgregarCategoria.Text = "Agregar Categoría";
            btnAgregarCategoria.UseVisualStyleBackColor = true;
            btnAgregarCategoria.Click += btnAgregarCategoria_Click;
            // 
            // btnConsultaCategoria
            // 
            btnConsultaCategoria.Location = new Point(455, 221);
            btnConsultaCategoria.Name = "btnConsultaCategoria";
            btnConsultaCategoria.Size = new Size(236, 45);
            btnConsultaCategoria.TabIndex = 14;
            btnConsultaCategoria.Text = "Consultar Categoría";
            btnConsultaCategoria.UseVisualStyleBackColor = true;
            btnConsultaCategoria.Click += btnConsultaCategoria_Click;
            // 
            // FrmHome
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConsultaCategoria);
            Controls.Add(btnAgregarCategoria);
            Controls.Add(btnConsultaUbicacion);
            Controls.Add(btnConsultaSucursal);
            Controls.Add(btnConsultaVendedor);
            Controls.Add(btnConsultaVehiculo);
            Controls.Add(btnConsultaCliente);
            Controls.Add(label3);
            Controls.Add(btnAsignar);
            Controls.Add(btnAgregarSucursal);
            Controls.Add(btnAgregarVendedor);
            Controls.Add(btnAgregarVehiculo);
            Controls.Add(label2);
            Controls.Add(btnAgregarCliente);
            Controls.Add(label1);
            Name = "FrmHome";
            Text = "FrmHome";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnAgregarCliente;
        private Label label2;
        private Button btnAgregarVehiculo;
        private Button btnAgregarVendedor;
        private Button btnAgregarSucursal;
        private Button btnAsignar;
        private Label label3;
        private Button btnConsultaUbicacion;
        private Button btnConsultaSucursal;
        private Button btnConsultaVendedor;
        private Button btnConsultaVehiculo;
        private Button btnConsultaCliente;
        private Button btnAgregarCategoria;
        private Button btnConsultaCategoria;
    }
}