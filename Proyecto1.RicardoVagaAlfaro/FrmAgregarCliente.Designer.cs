namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmAgregarCliente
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
            label2 = new Label();
            txtNombre = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtIdentificacion = new MaskedTextBox();
            dateNacimiento = new DateTimePicker();
            label5 = new Label();
            label6 = new Label();
            dateRegistro = new DateTimePicker();
            btnActivo = new RadioButton();
            btnInactivo = new RadioButton();
            gbEstado = new GroupBox();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            gbEstado.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(120, 24);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 1;
            label1.Text = "AutoMarket";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(202, 96);
            label2.Name = "label2";
            label2.Size = new Size(127, 20);
            label2.TabIndex = 2;
            label2.Text = "Registro Clientes";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(205, 146);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(227, 27);
            txtNombre.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 149);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 4;
            label3.Text = "Nombre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 182);
            label4.Name = "label4";
            label4.Size = new Size(147, 20);
            label4.TabIndex = 6;
            label4.Text = "Cédula(Incluir ceros):";
            // 
            // txtIdentificacion
            // 
            txtIdentificacion.Location = new Point(205, 179);
            txtIdentificacion.Mask = "0-0000-0000";
            txtIdentificacion.Name = "txtIdentificacion";
            txtIdentificacion.Size = new Size(147, 27);
            txtIdentificacion.TabIndex = 7;
            // 
            // dateNacimiento
            // 
            dateNacimiento.Location = new Point(205, 212);
            dateNacimiento.Name = "dateNacimiento";
            dateNacimiento.Size = new Size(291, 27);
            dateNacimiento.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(52, 217);
            label5.Name = "label5";
            label5.Size = new Size(149, 20);
            label5.TabIndex = 9;
            label5.Text = "Fecha de nacimiento:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(52, 250);
            label6.Name = "label6";
            label6.Size = new Size(126, 20);
            label6.TabIndex = 11;
            label6.Text = "Fecha de registro:";
            // 
            // dateRegistro
            // 
            dateRegistro.Location = new Point(205, 245);
            dateRegistro.Name = "dateRegistro";
            dateRegistro.Size = new Size(291, 27);
            dateRegistro.TabIndex = 10;
            // 
            // btnActivo
            // 
            btnActivo.AutoSize = true;
            btnActivo.Location = new Point(18, 26);
            btnActivo.Name = "btnActivo";
            btnActivo.Size = new Size(72, 24);
            btnActivo.TabIndex = 13;
            btnActivo.TabStop = true;
            btnActivo.Text = "Activo";
            btnActivo.UseVisualStyleBackColor = true;
            // 
            // btnInactivo
            // 
            btnInactivo.AutoSize = true;
            btnInactivo.Location = new Point(120, 26);
            btnInactivo.Name = "btnInactivo";
            btnInactivo.Size = new Size(82, 24);
            btnInactivo.TabIndex = 14;
            btnInactivo.TabStop = true;
            btnInactivo.Text = "Inactivo";
            btnInactivo.UseVisualStyleBackColor = true;
            // 
            // gbEstado
            // 
            gbEstado.Controls.Add(btnActivo);
            gbEstado.Controls.Add(btnInactivo);
            gbEstado.Location = new Point(52, 286);
            gbEstado.Name = "gbEstado";
            gbEstado.Size = new Size(246, 77);
            gbEstado.TabIndex = 15;
            gbEstado.TabStop = false;
            gbEstado.Text = "Estado:";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(416, 369);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(137, 42);
            btnLimpiar.TabIndex = 17;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(249, 369);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(137, 42);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmAgregarCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(590, 423);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(gbEstado);
            Controls.Add(label6);
            Controls.Add(dateRegistro);
            Controls.Add(label5);
            Controls.Add(dateNacimiento);
            Controls.Add(txtIdentificacion);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmAgregarCliente";
            Text = "FrmAgregarCliente";
            Load += FrmAgregarCliente_Load;
            gbEstado.ResumeLayout(false);
            gbEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNombre;
        private Label label3;
        private Label label4;
        private MaskedTextBox txtIdentificacion;
        private DateTimePicker dateNacimiento;
        private Label label5;
        private Label label6;
        private DateTimePicker dateRegistro;
        private RadioButton btnActivo;
        private RadioButton btnInactivo;
        private GroupBox gbEstado;
        private Button btnLimpiar;
        private Button btnGuardar;
    }
}