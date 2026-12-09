namespace Cines.UI
{
    partial class FrmPeliculas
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
            lblTituloPrincipal = new Label();
            lblTitulo = new Label();
            lblDirector = new Label();
            lblGenero = new Label();
            lblClasificacion = new Label();
            lblDuracion = new Label();
            txtTitulo = new TextBox();
            txtDirector = new TextBox();
            txtGenero = new TextBox();
            txtClasificacion = new TextBox();
            nudDuracion = new NumericUpDown();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvPeliculas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudDuracion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPeliculas).BeginInit();
            SuspendLayout();
            // 
            // lblTituloPrincipal
            // 
            lblTituloPrincipal.AutoSize = true;
            lblTituloPrincipal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloPrincipal.Location = new Point(25, 20);
            lblTituloPrincipal.Name = "lblTituloPrincipal";
            lblTituloPrincipal.Size = new Size(346, 30);
            lblTituloPrincipal.TabIndex = 0;
            lblTituloPrincipal.Text = "ADMINISTRACIÓN DE PELÍCULAS";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(30, 85);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(41, 15);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Título:";
            // 
            // lblDirector
            // 
            lblDirector.AutoSize = true;
            lblDirector.Location = new Point(30, 125);
            lblDirector.Name = "lblDirector";
            lblDirector.Size = new Size(52, 15);
            lblDirector.TabIndex = 2;
            lblDirector.Text = "Director:";
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.Location = new Point(30, 165);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(48, 15);
            lblGenero.TabIndex = 3;
            lblGenero.Text = "Género:";
            // 
            // lblClasificacion
            // 
            lblClasificacion.AutoSize = true;
            lblClasificacion.Location = new Point(30, 205);
            lblClasificacion.Name = "lblClasificacion";
            lblClasificacion.Size = new Size(77, 15);
            lblClasificacion.TabIndex = 4;
            lblClasificacion.Text = "Clasificación:";
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(30, 245);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(90, 15);
            lblDuracion.TabIndex = 5;
            lblDuracion.Text = "Duración (min):";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(170, 85);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(300, 23);
            txtTitulo.TabIndex = 6;
            // 
            // txtDirector
            // 
            txtDirector.Location = new Point(170, 125);
            txtDirector.Name = "txtDirector";
            txtDirector.Size = new Size(300, 23);
            txtDirector.TabIndex = 7;
            // 
            // txtGenero
            // 
            txtGenero.Location = new Point(170, 165);
            txtGenero.Name = "txtGenero";
            txtGenero.Size = new Size(300, 23);
            txtGenero.TabIndex = 8;
            // 
            // txtClasificacion
            // 
            txtClasificacion.Location = new Point(170, 205);
            txtClasificacion.Name = "txtClasificacion";
            txtClasificacion.Size = new Size(300, 23);
            txtClasificacion.TabIndex = 9;
            // 
            // nudDuracion
            // 
            nudDuracion.Location = new Point(170, 245);
            nudDuracion.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudDuracion.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDuracion.Name = "nudDuracion";
            nudDuracion.Size = new Size(120, 23);
            nudDuracion.TabIndex = 10;
            nudDuracion.Value = new decimal(new int[] { 90, 0, 0, 0 });
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(30, 310);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 35);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(150, 310);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(110, 35);
            btnEditar.TabIndex = 12;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(270, 310);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 35);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(390, 310);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 35);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // dgvPeliculas
            // 
            dgvPeliculas.AllowUserToAddRows = false;
            dgvPeliculas.AllowUserToDeleteRows = false;
            dgvPeliculas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPeliculas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeliculas.Location = new Point(30, 380);
            dgvPeliculas.MultiSelect = false;
            dgvPeliculas.Name = "dgvPeliculas";
            dgvPeliculas.ReadOnly = true;
            dgvPeliculas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPeliculas.Size = new Size(930, 180);
            dgvPeliculas.TabIndex = 15;
            // 
            // FrmPeliculas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(dgvPeliculas);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(nudDuracion);
            Controls.Add(txtClasificacion);
            Controls.Add(txtGenero);
            Controls.Add(txtDirector);
            Controls.Add(txtTitulo);
            Controls.Add(lblDuracion);
            Controls.Add(lblClasificacion);
            Controls.Add(lblGenero);
            Controls.Add(lblDirector);
            Controls.Add(lblTitulo);
            Controls.Add(lblTituloPrincipal);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPeliculas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administración de Películas";
            Load += FrmPeliculas_Load_1;
            ((System.ComponentModel.ISupportInitialize)nudDuracion).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPeliculas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloPrincipal;
        private Label lblTitulo;
        private Label lblDirector;
        private Label lblGenero;
        private Label lblClasificacion;
        private Label lblDuracion;
        private TextBox txtTitulo;
        private TextBox txtDirector;
        private TextBox txtGenero;
        private TextBox txtClasificacion;
        private NumericUpDown nudDuracion;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvPeliculas;
    }
}