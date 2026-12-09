namespace Cines.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTituloPrincipal = new Label();
            lblSubtitulo = new Label();
            menuPrincipal = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            administracionToolStripMenuItem = new ToolStripMenuItem();
            administracionToolStripMenuItem1 = new ToolStripMenuItem();
            peliculasToolStripMenuItem = new ToolStripMenuItem();
            peliculToolStripMenuItem1 = new ToolStripMenuItem();
            salasToolStripMenuItem = new ToolStripMenuItem();
            funcionesToolStripMenuItem = new ToolStripMenuItem();
            actoresToolStripMenuItem = new ToolStripMenuItem();
            tarifasToolStripMenuItem = new ToolStripMenuItem();
            peliculasYActoresToolStripMenuItem = new ToolStripMenuItem();
            buscarEnCinesToolStripMenuItem = new ToolStripMenuItem();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            menuPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // lblTituloPrincipal
            // 
            lblTituloPrincipal.AutoSize = true;
            lblTituloPrincipal.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloPrincipal.ForeColor = Color.MidnightBlue;
            lblTituloPrincipal.Location = new Point(30, 25);
            lblTituloPrincipal.Name = "lblTituloPrincipal";
            lblTituloPrincipal.Size = new Size(250, 45);
            lblTituloPrincipal.TabIndex = 0;
            lblTituloPrincipal.Text = "CINESOLUTION";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.DimGray;
            lblSubtitulo.Location = new Point(33, 80);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(206, 21);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Sistema de Gestión de Cines";
            // 
            // menuPrincipal
            // 
            menuPrincipal.BackColor = Color.White;
            menuPrincipal.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, administracionToolStripMenuItem1, buscarEnCinesToolStripMenuItem, ayudaToolStripMenuItem });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(1084, 24);
            menuPrincipal.TabIndex = 2;
            menuPrincipal.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { administracionToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 20);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // administracionToolStripMenuItem
            // 
            administracionToolStripMenuItem.Name = "administracionToolStripMenuItem";
            administracionToolStripMenuItem.Size = new Size(155, 22);
            administracionToolStripMenuItem.Text = "Administracion";
            // 
            // administracionToolStripMenuItem1
            // 
            administracionToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { peliculasToolStripMenuItem, peliculToolStripMenuItem1, salasToolStripMenuItem, funcionesToolStripMenuItem, actoresToolStripMenuItem, tarifasToolStripMenuItem, peliculasYActoresToolStripMenuItem });
            administracionToolStripMenuItem1.Name = "administracionToolStripMenuItem1";
            administracionToolStripMenuItem1.Size = new Size(100, 20);
            administracionToolStripMenuItem1.Text = "Administración";
            // 
            // peliculasToolStripMenuItem
            // 
            peliculasToolStripMenuItem.Name = "peliculasToolStripMenuItem";
            peliculasToolStripMenuItem.Size = new Size(172, 22);
            peliculasToolStripMenuItem.Text = "Películas";
            peliculasToolStripMenuItem.Click += peliculToolStripMenuItem_Click;
            // 
            // peliculToolStripMenuItem1
            // 
            peliculToolStripMenuItem1.Name = "peliculToolStripMenuItem1";
            peliculToolStripMenuItem1.Size = new Size(172, 22);
            peliculToolStripMenuItem1.Text = "Cines";
            peliculToolStripMenuItem1.Click += cinesToolStripMenuItem_Click;
            // 
            // salasToolStripMenuItem
            // 
            salasToolStripMenuItem.Name = "salasToolStripMenuItem";
            salasToolStripMenuItem.Size = new Size(172, 22);
            salasToolStripMenuItem.Text = "Salas";
            salasToolStripMenuItem.Click += salasToolStripMenuItem_Click;
            // 
            // funcionesToolStripMenuItem
            // 
            funcionesToolStripMenuItem.Name = "funcionesToolStripMenuItem";
            funcionesToolStripMenuItem.Size = new Size(172, 22);
            funcionesToolStripMenuItem.Text = "Funciones";
            funcionesToolStripMenuItem.Click += funcionesToolStripMenuItem_Click;
            // 
            // actoresToolStripMenuItem
            // 
            actoresToolStripMenuItem.Name = "actoresToolStripMenuItem";
            actoresToolStripMenuItem.Size = new Size(172, 22);
            actoresToolStripMenuItem.Text = "Actores";
            actoresToolStripMenuItem.Click += actoresToolStripMenuItem_Click;
            // 
            // tarifasToolStripMenuItem
            // 
            tarifasToolStripMenuItem.Name = "tarifasToolStripMenuItem";
            tarifasToolStripMenuItem.Size = new Size(172, 22);
            tarifasToolStripMenuItem.Text = "Tarifas";
            tarifasToolStripMenuItem.Click += tarifasToolStripMenuItem_Click;
            // 
            // peliculasYActoresToolStripMenuItem
            // 
            peliculasYActoresToolStripMenuItem.Name = "peliculasYActoresToolStripMenuItem";
            peliculasYActoresToolStripMenuItem.Size = new Size(172, 22);
            peliculasYActoresToolStripMenuItem.Text = "Peliculas y Actores";
            peliculasYActoresToolStripMenuItem.Click += peliculaActoresToolStripMenuItem_Click;
            // 
            // buscarEnCinesToolStripMenuItem
            // 
            buscarEnCinesToolStripMenuItem.Name = "buscarEnCinesToolStripMenuItem";
            buscarEnCinesToolStripMenuItem.Size = new Size(102, 20);
            buscarEnCinesToolStripMenuItem.Text = "Buscar en Cines";
            buscarEnCinesToolStripMenuItem.Click += carteleraToolStripMenuItem_Click;
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Size = new Size(53, 20);
            ayudaToolStripMenuItem.Text = "Ayuda";
            ayudaToolStripMenuItem.Click += ayudaToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 661);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTituloPrincipal);
            Controls.Add(menuPrincipal);
            MainMenuStrip = menuPrincipal;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CineSolution - Sistema de Gestión de Cines";
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloPrincipal;
        private Label lblSubtitulo;
        private MenuStrip menuPrincipal;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem administracionToolStripMenuItem;
        private ToolStripMenuItem administracionToolStripMenuItem1;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private ToolStripMenuItem peliculasToolStripMenuItem;
        private ToolStripMenuItem peliculToolStripMenuItem1;
        private ToolStripMenuItem salasToolStripMenuItem;
        private ToolStripMenuItem funcionesToolStripMenuItem;
        private ToolStripMenuItem actoresToolStripMenuItem;
        private ToolStripMenuItem tarifasToolStripMenuItem;
        private ToolStripMenuItem peliculasYActoresToolStripMenuItem;
        private ToolStripMenuItem buscarEnCinesToolStripMenuItem;
    }
}
