namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmAgregarVendedor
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
            label6 = new Label();
            dateIngreso = new DateTimePicker();
            label5 = new Label();
            dateNacimiento = new DateTimePicker();
            txtIdentificacion = new MaskedTextBox();
            label4 = new Label();
            label3 = new Label();
            txtNombre = new TextBox();
            txtTelefono = new MaskedTextBox();
            label7 = new Label();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(206, 94);
            label2.Name = "label2";
            label2.Size = new Size(154, 20);
            label2.TabIndex = 8;
            label2.Text = "Registro Vendedores";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(127, 22);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 7;
            label1.Text = "AutoMarket";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(53, 232);
            label6.Name = "label6";
            label6.Size = new Size(124, 20);
            label6.TabIndex = 19;
            label6.Text = "Fecha de ingreso:";
            // 
            // dateIngreso
            // 
            dateIngreso.Location = new Point(206, 227);
            dateIngreso.Name = "dateIngreso";
            dateIngreso.Size = new Size(291, 27);
            dateIngreso.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(53, 199);
            label5.Name = "label5";
            label5.Size = new Size(149, 20);
            label5.TabIndex = 17;
            label5.Text = "Fecha de nacimiento:";
            // 
            // dateNacimiento
            // 
            dateNacimiento.Location = new Point(206, 194);
            dateNacimiento.Name = "dateNacimiento";
            dateNacimiento.Size = new Size(291, 27);
            dateNacimiento.TabIndex = 16;
            // 
            // txtIdentificacion
            // 
            txtIdentificacion.Location = new Point(206, 161);
            txtIdentificacion.Mask = "0-0000-0000";
            txtIdentificacion.Name = "txtIdentificacion";
            txtIdentificacion.Size = new Size(147, 27);
            txtIdentificacion.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 164);
            label4.Name = "label4";
            label4.Size = new Size(147, 20);
            label4.TabIndex = 14;
            label4.Text = "Cédula(Incluir ceros):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 131);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 13;
            label3.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(206, 128);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(227, 27);
            txtNombre.TabIndex = 12;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(206, 260);
            txtTelefono.Mask = "(999)0000-0000";
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(147, 27);
            txtTelefono.TabIndex = 21;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(53, 263);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 20;
            label7.Text = "Teléfono:";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(360, 333);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(137, 42);
            btnLimpiar.TabIndex = 23;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(197, 333);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(137, 42);
            btnGuardar.TabIndex = 22;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmAgregarVendedor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(565, 415);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(txtTelefono);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dateIngreso);
            Controls.Add(label5);
            Controls.Add(dateNacimiento);
            Controls.Add(txtIdentificacion);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmAgregarVendedor";
            Text = "FrmAgregarVendedor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Label label6;
        private DateTimePicker dateIngreso;
        private Label label5;
        private DateTimePicker dateNacimiento;
        private MaskedTextBox txtIdentificacion;
        private Label label4;
        private Label label3;
        private TextBox txtNombre;
        private MaskedTextBox txtTelefono;
        private Label label7;
        private Button btnLimpiar;
        private Button btnGuardar;
    }
}