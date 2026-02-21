namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmUbicacion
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
            cbVehiculo = new ComboBox();
            cbSucursal = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            label5 = new Label();
            numCantidad = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(122, 113);
            label2.Name = "label2";
            label2.Size = new Size(242, 20);
            label2.TabIndex = 8;
            label2.Text = "Asignación de vehículo a sucursal";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(90, 41);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 7;
            label1.Text = "AutoMarket";
            // 
            // cbVehiculo
            // 
            cbVehiculo.FormattingEnabled = true;
            cbVehiculo.Location = new Point(14, 194);
            cbVehiculo.Name = "cbVehiculo";
            cbVehiculo.Size = new Size(228, 28);
            cbVehiculo.TabIndex = 9;
            // 
            // cbSucursal
            // 
            cbSucursal.FormattingEnabled = true;
            cbSucursal.Location = new Point(248, 194);
            cbSucursal.Name = "cbSucursal";
            cbSucursal.Size = new Size(228, 28);
            cbSucursal.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 171);
            label3.Name = "label3";
            label3.Size = new Size(155, 20);
            label3.TabIndex = 11;
            label3.Text = "Seleccione el vehículo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(280, 171);
            label4.Name = "label4";
            label4.Size = new Size(152, 20);
            label4.TabIndex = 12;
            label4.Text = "Seleccione la sucursal";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(253, 309);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(137, 42);
            btnLimpiar.TabIndex = 21;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(90, 309);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(137, 42);
            btnGuardar.TabIndex = 20;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 254);
            label5.Name = "label5";
            label5.Size = new Size(158, 20);
            label5.TabIndex = 22;
            label5.Text = "Cantidad de vehículos:";
            // 
            // numCantidad
            // 
            numCantidad.Location = new Point(178, 254);
            numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(64, 27);
            numCantidad.TabIndex = 23;
            numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // FrmUbicacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 399);
            Controls.Add(numCantidad);
            Controls.Add(label5);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cbSucursal);
            Controls.Add(cbVehiculo);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmUbicacion";
            Text = "FrmUbicacion";
            Load += FrmUbicacion_Load;
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private ComboBox cbVehiculo;
        private ComboBox cbSucursal;
        private Label label3;
        private Label label4;
        private Button btnLimpiar;
        private Button btnGuardar;
        private Label label5;
        private NumericUpDown numCantidad;
    }
}