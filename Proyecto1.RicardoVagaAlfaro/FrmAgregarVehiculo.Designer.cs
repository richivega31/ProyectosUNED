namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmAgregarVehiculo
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
            txtMarca = new TextBox();
            label4 = new Label();
            txtModelo = new TextBox();
            numAnio = new NumericUpDown();
            label5 = new Label();
            label6 = new Label();
            txtPrecio = new TextBox();
            label7 = new Label();
            cbCategoria = new ComboBox();
            gbEstado = new GroupBox();
            btnNuevo = new RadioButton();
            btnUsado = new RadioButton();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            gbEstado.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(188, 94);
            label2.Name = "label2";
            label2.Size = new Size(138, 20);
            label2.TabIndex = 6;
            label2.Text = "Registro Vehículos";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(109, 22);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 5;
            label1.Text = "AutoMarket";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 139);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 8;
            label3.Text = "Marca:";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(152, 136);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(227, 27);
            txtMarca.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 172);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 10;
            label4.Text = "Modelo:";
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(152, 169);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(227, 27);
            txtModelo.TabIndex = 9;
            // 
            // numAnio
            // 
            numAnio.Location = new Point(152, 202);
            numAnio.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numAnio.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(150, 27);
            numAnio.TabIndex = 11;
            numAnio.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(43, 204);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 12;
            label5.Text = "Año:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(43, 238);
            label6.Name = "label6";
            label6.Size = new Size(53, 20);
            label6.TabIndex = 14;
            label6.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(152, 235);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(227, 27);
            txtPrecio.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(43, 271);
            label7.Name = "label7";
            label7.Size = new Size(77, 20);
            label7.TabIndex = 15;
            label7.Text = "Categoría:";
            // 
            // cbCategoria
            // 
            cbCategoria.FormattingEnabled = true;
            cbCategoria.Location = new Point(151, 268);
            cbCategoria.Name = "cbCategoria";
            cbCategoria.Size = new Size(228, 28);
            cbCategoria.TabIndex = 16;
            // 
            // gbEstado
            // 
            gbEstado.Controls.Add(btnNuevo);
            gbEstado.Controls.Add(btnUsado);
            gbEstado.Location = new Point(43, 313);
            gbEstado.Name = "gbEstado";
            gbEstado.Size = new Size(246, 77);
            gbEstado.TabIndex = 17;
            gbEstado.TabStop = false;
            gbEstado.Text = "Estado:";
            // 
            // btnNuevo
            // 
            btnNuevo.AutoSize = true;
            btnNuevo.Location = new Point(18, 26);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(73, 24);
            btnNuevo.TabIndex = 13;
            btnNuevo.TabStop = true;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnUsado
            // 
            btnUsado.AutoSize = true;
            btnUsado.Location = new Point(120, 26);
            btnUsado.Name = "btnUsado";
            btnUsado.Size = new Size(72, 24);
            btnUsado.TabIndex = 14;
            btnUsado.TabStop = true;
            btnUsado.Text = "Usado";
            btnUsado.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(387, 396);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(137, 42);
            btnLimpiar.TabIndex = 19;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(224, 396);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(137, 42);
            btnGuardar.TabIndex = 18;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmAgregarVehiculo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(558, 450);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(gbEstado);
            Controls.Add(cbCategoria);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtPrecio);
            Controls.Add(label5);
            Controls.Add(numAnio);
            Controls.Add(label4);
            Controls.Add(txtModelo);
            Controls.Add(label3);
            Controls.Add(txtMarca);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmAgregarVehiculo";
            Text = "FrmAgregarVehiculo";
            Load += FrmAgregarVehiculo_Load;
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            gbEstado.ResumeLayout(false);
            gbEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox txtMarca;
        private Label label4;
        private TextBox txtModelo;
        private NumericUpDown numAnio;
        private Label label5;
        private Label label6;
        private TextBox txtPrecio;
        private Label label7;
        private ComboBox cbCategoria;
        private GroupBox gbEstado;
        private RadioButton btnNuevo;
        private RadioButton btnUsado;
        private Button btnLimpiar;
        private Button btnGuardar;
    }
}