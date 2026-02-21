namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmAgregarSucursal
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
            label3 = new Label();
            txtNombre = new TextBox();
            label4 = new Label();
            txtDireccion = new TextBox();
            txtTelefono = new MaskedTextBox();
            label7 = new Label();
            cbEncargado = new ComboBox();
            label5 = new Label();
            gbEstado = new GroupBox();
            btnActivo = new RadioButton();
            btnInactivo = new RadioButton();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            gbEstado.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(220, 91);
            label2.Name = "label2";
            label2.Size = new Size(145, 20);
            label2.TabIndex = 10;
            label2.Text = "Registro Sucursales";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(141, 19);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 9;
            label1.Text = "AutoMarket";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 157);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 15;
            label3.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(199, 154);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(227, 27);
            txtNombre.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(46, 190);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 17;
            label4.Text = "Dirección:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(199, 187);
            txtDireccion.Multiline = true;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(372, 55);
            txtDireccion.TabIndex = 16;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(199, 248);
            txtTelefono.Mask = "(999)0000-0000";
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(147, 27);
            txtTelefono.TabIndex = 23;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(46, 251);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 22;
            label7.Text = "Teléfono:";
            // 
            // cbEncargado
            // 
            cbEncargado.FormattingEnabled = true;
            cbEncargado.Location = new Point(198, 281);
            cbEncargado.Name = "cbEncargado";
            cbEncargado.Size = new Size(228, 28);
            cbEncargado.TabIndex = 25;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(46, 284);
            label5.Name = "label5";
            label5.Size = new Size(151, 20);
            label5.TabIndex = 24;
            label5.Text = "Vendedor Encargado:";
            // 
            // gbEstado
            // 
            gbEstado.Controls.Add(btnActivo);
            gbEstado.Controls.Add(btnInactivo);
            gbEstado.Location = new Point(46, 328);
            gbEstado.Name = "gbEstado";
            gbEstado.Size = new Size(264, 79);
            gbEstado.TabIndex = 26;
            gbEstado.TabStop = false;
            gbEstado.Text = "Estado:";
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
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(434, 417);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(137, 42);
            btnLimpiar.TabIndex = 28;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(271, 417);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(137, 42);
            btnGuardar.TabIndex = 27;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmAgregarSucursal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 485);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(gbEstado);
            Controls.Add(cbEncargado);
            Controls.Add(label5);
            Controls.Add(txtTelefono);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(txtDireccion);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmAgregarSucursal";
            Text = "FrmAgregarSucursal";
            Load += FrmAgregarSucursal_Load;
            gbEstado.ResumeLayout(false);
            gbEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox txtNombre;
        private Label label4;
        private TextBox txtDireccion;
        private MaskedTextBox txtTelefono;
        private Label label7;
        private ComboBox cbEncargado;
        private Label label5;
        private GroupBox gbEstado;
        private RadioButton btnActivo;
        private RadioButton btnInactivo;
        private Button btnLimpiar;
        private Button btnGuardar;
    }
}