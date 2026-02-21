namespace Proyecto1.RicardoVagaAlfaro
{
    partial class FrmMostrarCategorias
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
            grdCategorias = new DataGridView();
            IdCategoria = new DataGridViewTextBoxColumn();
            NombreCategoria = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)grdCategorias).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(318, 99);
            label2.Name = "label2";
            label2.Size = new Size(148, 20);
            label2.TabIndex = 9;
            label2.Text = "Consulta Categorías";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(236, 27);
            label1.Name = "label1";
            label1.Size = new Size(306, 72);
            label1.TabIndex = 8;
            label1.Text = "AutoMarket";
            // 
            // grdCategorias
            // 
            grdCategorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdCategorias.Columns.AddRange(new DataGridViewColumn[] { IdCategoria, NombreCategoria, Descripcion });
            grdCategorias.Location = new Point(12, 131);
            grdCategorias.Name = "grdCategorias";
            grdCategorias.RowHeadersWidth = 51;
            grdCategorias.Size = new Size(776, 307);
            grdCategorias.TabIndex = 10;
            // 
            // IdCategoria
            // 
            IdCategoria.HeaderText = "ID";
            IdCategoria.MinimumWidth = 6;
            IdCategoria.Name = "IdCategoria";
            IdCategoria.ReadOnly = true;
            IdCategoria.Width = 125;
            // 
            // NombreCategoria
            // 
            NombreCategoria.HeaderText = "Categoria";
            NombreCategoria.MinimumWidth = 6;
            NombreCategoria.Name = "NombreCategoria";
            NombreCategoria.ReadOnly = true;
            NombreCategoria.Width = 125;
            // 
            // Descripcion
            // 
            Descripcion.HeaderText = "Descripción";
            Descripcion.MinimumWidth = 6;
            Descripcion.Name = "Descripcion";
            Descripcion.ReadOnly = true;
            Descripcion.Width = 125;
            // 
            // FrmMostrarCategorias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grdCategorias);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmMostrarCategorias";
            Text = "FrmMostrarCategorias";
            Load += FrmMostrarCategorias_Load;
            ((System.ComponentModel.ISupportInitialize)grdCategorias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private DataGridView grdCategorias;
        private DataGridViewTextBoxColumn IdCategoria;
        private DataGridViewTextBoxColumn NombreCategoria;
        private DataGridViewTextBoxColumn Descripcion;
    }
}