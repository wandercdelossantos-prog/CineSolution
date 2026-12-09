namespace Cines.UI
{
    partial class FrmTarifas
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
            lblCine = new Label();
            lblTipo = new Label();
            lblPrecio = new Label();
            cboCine = new ComboBox();
            txtTipo = new TextBox();
            nudPrecio = new NumericUpDown();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvTarifas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTarifas).BeginInit();
            SuspendLayout();
            // 
            // lblTituloPrincipal
            // 
            lblTituloPrincipal.AutoSize = true;
            lblTituloPrincipal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloPrincipal.ForeColor = Color.MidnightBlue;
            lblTituloPrincipal.Location = new Point(13, 10);
            lblTituloPrincipal.Margin = new Padding(2, 0, 2, 0);
            lblTituloPrincipal.Name = "lblTituloPrincipal";
            lblTituloPrincipal.Size = new Size(322, 30);
            lblTituloPrincipal.TabIndex = 0;
            lblTituloPrincipal.Text = "ADMINISTRACIÓN DE TARIFAS";
            // 
            // lblCine
            // 
            lblCine.AutoSize = true;
            lblCine.Location = new Point(30, 100);
            lblCine.Margin = new Padding(2, 0, 2, 0);
            lblCine.Name = "lblCine";
            lblCine.Size = new Size(34, 15);
            lblCine.TabIndex = 1;
            lblCine.Text = "Cine:";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(30, 145);
            lblTipo.Margin = new Padding(2, 0, 2, 0);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(80, 15);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo de tarifa:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(30, 190);
            lblPrecio.Margin = new Padding(2, 0, 2, 0);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(75, 15);
            lblPrecio.TabIndex = 3;
            lblPrecio.Text = "Precio (RD$):";
            // 
            // cboCine
            // 
            cboCine.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCine.FormattingEnabled = true;
            cboCine.Location = new Point(170, 100);
            cboCine.Name = "cboCine";
            cboCine.Size = new Size(300, 23);
            cboCine.TabIndex = 4;
            // 
            // txtTipo
            // 
            txtTipo.Location = new Point(170, 145);
            txtTipo.Name = "txtTipo";
            txtTipo.Size = new Size(300, 23);
            txtTipo.TabIndex = 5;
            // 
            // nudPrecio
            // 
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudPrecio.Location = new Point(170, 190);
            nudPrecio.Margin = new Padding(1, 0, 1, 0);
            nudPrecio.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(150, 23);
            nudPrecio.TabIndex = 6;
            nudPrecio.Value = new decimal(new int[] { 350, 0, 0, 0 });
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(30, 280);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 35);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(150, 280);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(110, 35);
            btnEditar.TabIndex = 8;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(270, 280);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 35);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(390, 280);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 35);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // dgvTarifas
            // 
            dgvTarifas.AllowUserToAddRows = false;
            dgvTarifas.AllowUserToDeleteRows = false;
            dgvTarifas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTarifas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTarifas.Location = new Point(30, 370);
            dgvTarifas.MultiSelect = false;
            dgvTarifas.Name = "dgvTarifas";
            dgvTarifas.ReadOnly = true;
            dgvTarifas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTarifas.Size = new Size(930, 220);
            dgvTarifas.TabIndex = 11;
            // 
            // FrmTarifas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(dgvTarifas);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(nudPrecio);
            Controls.Add(txtTipo);
            Controls.Add(cboCine);
            Controls.Add(lblPrecio);
            Controls.Add(lblTipo);
            Controls.Add(lblCine);
            Controls.Add(lblTituloPrincipal);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmTarifas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administración de Tarifas";
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTarifas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloPrincipal;
        private Label lblCine;
        private Label lblTipo;
        private Label lblPrecio;
        private ComboBox cboCine;
        private TextBox txtTipo;
        private NumericUpDown nudPrecio;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvTarifas;
    }
}