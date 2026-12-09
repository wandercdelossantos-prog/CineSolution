namespace Cines.UI
{
    partial class FrmCines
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
            lblNombre = new Label();
            lblCalle = new Label();
            lblNumero = new Label();
            lblTelefono = new Label();
            txtNombre = new TextBox();
            txtCalle = new TextBox();
            txtNumero = new TextBox();
            txtTelefono = new TextBox();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvCines = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCines).BeginInit();
            SuspendLayout();
            // 
            // lblTituloPrincipal
            // 
            lblTituloPrincipal.AutoSize = true;
            lblTituloPrincipal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloPrincipal.ForeColor = Color.MidnightBlue;
            lblTituloPrincipal.Location = new Point(25, 20);
            lblTituloPrincipal.Name = "lblTituloPrincipal";
            lblTituloPrincipal.Size = new Size(298, 30);
            lblTituloPrincipal.TabIndex = 0;
            lblTituloPrincipal.Text = "ADMINISTRACIÓN DE CINES";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(30, 100);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblCalle
            // 
            lblCalle.AutoSize = true;
            lblCalle.Location = new Point(30, 145);
            lblCalle.Name = "lblCalle";
            lblCalle.Size = new Size(36, 15);
            lblCalle.TabIndex = 2;
            lblCalle.Text = "Calle:";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(30, 190);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(54, 15);
            lblNumero.TabIndex = 3;
            lblNumero.Text = "Número:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(30, 235);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(170, 100);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(300, 23);
            txtNombre.TabIndex = 5;
            // 
            // txtCalle
            // 
            txtCalle.Location = new Point(170, 145);
            txtCalle.Name = "txtCalle";
            txtCalle.Size = new Size(300, 23);
            txtCalle.TabIndex = 6;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(170, 190);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(150, 23);
            txtNumero.TabIndex = 7;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(170, 235);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(200, 23);
            txtTelefono.TabIndex = 8;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(30, 310);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 35);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(150, 310);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(110, 35);
            btnEditar.TabIndex = 10;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(270, 310);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 35);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(390, 310);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 35);
            btnLimpiar.TabIndex = 12;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // dgvCines
            // 
            dgvCines.AllowUserToAddRows = false;
            dgvCines.AllowUserToDeleteRows = false;
            dgvCines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCines.Location = new Point(30, 450);
            dgvCines.MultiSelect = false;
            dgvCines.Name = "dgvCines";
            dgvCines.ReadOnly = true;
            dgvCines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCines.Size = new Size(930, 150);
            dgvCines.TabIndex = 13;
            // 
            // FrmCines
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(dgvCines);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(txtTelefono);
            Controls.Add(txtNumero);
            Controls.Add(txtCalle);
            Controls.Add(txtNombre);
            Controls.Add(lblTelefono);
            Controls.Add(lblNumero);
            Controls.Add(lblCalle);
            Controls.Add(lblNombre);
            Controls.Add(lblTituloPrincipal);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmCines";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administración de Cines";
            ((System.ComponentModel.ISupportInitialize)dgvCines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloPrincipal;
        private Label lblNombre;
        private Label lblCalle;
        private Label lblNumero;
        private Label lblTelefono;
        private TextBox txtNombre;
        private TextBox txtCalle;
        private TextBox txtNumero;
        private TextBox txtTelefono;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvCines;
    }
}