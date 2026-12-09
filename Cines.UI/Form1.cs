using Microsoft.Extensions.DependencyInjection;

namespace Cines.UI
{
    public partial class Form1 : Form
    {
        private readonly IServiceProvider? _serviceProvider;

        // Constructor para el diseñador
        public Form1()
        {
            InitializeComponent();
        }

        // Constructor utilizado por la aplicación
        public Form1(IServiceProvider serviceProvider)
            : this()
        {
            _serviceProvider = serviceProvider;
        }

        // Administración de Películas
        private void peliculToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_serviceProvider == null)
                return;

            using var scope = _serviceProvider.CreateScope();

            var formulario = scope.ServiceProvider
                .GetRequiredService<FrmPeliculas>();

            formulario.ShowDialog(this);
        }

        // Administración de Cines
        private void cinesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_serviceProvider == null)
                return;

            using var scope = _serviceProvider.CreateScope();

            var formulario = scope.ServiceProvider
                .GetRequiredService<FrmCines>();

            formulario.ShowDialog(this);
        }

        // Administración de Salas
        private void salasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_serviceProvider == null)
                return;

            using var scope = _serviceProvider.CreateScope();

            var formulario = scope.ServiceProvider
                .GetRequiredService<FrmSalas>();

            formulario.ShowDialog(this);
        }

        // Administración de Actores
        private void actoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_serviceProvider == null)
                return;

            using var scope = _serviceProvider.CreateScope();

            var formulario = scope.ServiceProvider
                .GetRequiredService<FrmActores>();

            formulario.ShowDialog(this);
        }

        // Administración de Tarifas
        private void tarifasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_serviceProvider == null)
                return;

            using var scope = _serviceProvider.CreateScope();

            var formulario = scope.ServiceProvider
                .GetRequiredService<FrmTarifas>();

            formulario.ShowDialog(this);
        }

        // Administración de Funciones
        private void funcionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_serviceProvider == null)
                return;

            using var scope = _serviceProvider.CreateScope();

            var formulario = scope.ServiceProvider
                .GetRequiredService<FrmFunciones>();

            formulario.ShowDialog(this);
        }

        // Administración de Películas y Actores
        private void peliculaActoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_serviceProvider == null)
                return;

            using var scope = _serviceProvider.CreateScope();

            var formulario = scope.ServiceProvider
                .GetRequiredService<FrmPeliculaActores>();

            formulario.ShowDialog(this);
        }

        // Cartelera y Consultas
        private void carteleraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_serviceProvider == null)
                return;

            using var scope = _serviceProvider.CreateScope();

            var formulario = scope.ServiceProvider
                .GetRequiredService<FrmCartelera>();

            formulario.ShowDialog(this);
        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}