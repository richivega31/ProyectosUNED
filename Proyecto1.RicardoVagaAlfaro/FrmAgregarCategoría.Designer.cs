namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmAgregarCategoría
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
            txtDescripcion = new TextBox();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(198, 110);
            label2.Name = "label2";
            label2.Size = new Size(209, 20);
            label2.TabIndex = 4;
            label2.Text = "Registro Categoría Vehículos";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(150, 38);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 3;
            label1.Text = "AutoMarket";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 174);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 6;
            label3.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(198, 171);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(227, 27);
            txtNombre.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 207);
            label4.Name = "label4";
            label4.Size = new Size(90, 20);
            label4.TabIndex = 8;
            label4.Text = "Descripción:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(198, 204);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(372, 135);
            txtDescripcion.TabIndex = 7;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(270, 359);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(137, 42);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(433, 359);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(137, 42);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FrmAgregarCategoría
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(602, 425);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(label4);
            Controls.Add(txtDescripcion);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmAgregarCategoría";
            Text = "FrmAgregarCategoría";
            Load += FrmAgregarCategoría_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox txtNombre;
        private Label label4;
        private TextBox txtDescripcion;
        private Button btnGuardar;
        private Button btnLimpiar;
    }
}