using Cines.BLL.Services;
using Cines.Entity;

namespace Cines.UI
{
    public partial class FrmPeliculas : Form
    {
        private readonly PeliculaService _peliculaService;
        private int _peliculaIdSeleccionada = 0;

        public FrmPeliculas(PeliculaService peliculaService)
        {
            InitializeComponent();

            _peliculaService = peliculaService;

            Load += FrmPeliculas_Load;

            btnGuardar.Click += btnGuardar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvPeliculas.CellClick += dgvPeliculas_CellClick;

            ActualizarEstadoBotones();
        }

        private async void FrmPeliculas_Load(object? sender, EventArgs e)
        {
            await CargarPeliculasAsync();
        }

        private async Task CargarPeliculasAsync()
        {
            try
            {
                var peliculas = await _peliculaService.ObtenerTodasAsync();

                dgvPeliculas.DataSource = null;

                dgvPeliculas.DataSource = peliculas.Select(p => new
                {
                    p.PeliculaId,
                    p.Titulo,
                    p.Director,
                    p.Genero,
                    p.Clasificacion,
                    p.DuracionMinutos
                }).ToList();

                dgvPeliculas.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar películas: " + ex.Message);
            }
        }

        private Pelicula ObtenerDatosFormulario()
        {
            return new Pelicula
            {
                PeliculaId = _peliculaIdSeleccionada,
                Titulo = txtTitulo.Text.Trim(),
                Director = txtDirector.Text.Trim(),
                Genero = txtGenero.Text.Trim(),
                Clasificacion = txtClasificacion.Text.Trim(),
                DuracionMinutos = (int)nudDuracion.Value
            };
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var pelicula = ObtenerDatosFormulario();

                pelicula.PeliculaId = 0;

                await _peliculaService.AgregarAsync(pelicula);

                MessageBox.Show("Película guardada correctamente.");

                LimpiarFormulario();

                await CargarPeliculasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnEditar_Click(object? sender, EventArgs e)
        {
            if (_peliculaIdSeleccionada == 0)
            {
                MessageBox.Show("Selecciona una película.");
                return;
            }

            try
            {
                var pelicula = ObtenerDatosFormulario();

                await _peliculaService.ActualizarAsync(pelicula);

                MessageBox.Show("Película actualizada correctamente.");

                LimpiarFormulario();

                await CargarPeliculasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (_peliculaIdSeleccionada == 0)
            {
                MessageBox.Show("Selecciona una película.");
                return;
            }

            var respuesta = MessageBox.Show(
                "¿Deseas eliminar esta película?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                await _peliculaService.EliminarAsync(
                    _peliculaIdSeleccionada);

                MessageBox.Show("Película eliminada correctamente.");

                LimpiarFormulario();

                await CargarPeliculasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void dgvPeliculas_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var fila = dgvPeliculas.Rows[e.RowIndex];

            _peliculaIdSeleccionada =
                Convert.ToInt32(fila.Cells["PeliculaId"].Value);

            txtTitulo.Text =
                fila.Cells["Titulo"].Value?.ToString() ?? "";

            txtDirector.Text =
                fila.Cells["Director"].Value?.ToString() ?? "";

            txtGenero.Text =
                fila.Cells["Genero"].Value?.ToString() ?? "";

            txtClasificacion.Text =
                fila.Cells["Clasificacion"].Value?.ToString() ?? "";

            nudDuracion.Value =
                Convert.ToDecimal(fila.Cells["DuracionMinutos"].Value);

            ActualizarEstadoBotones();
        }
        private void ActualizarEstadoBotones()
        {
            bool editando = _peliculaIdSeleccionada > 0;

            btnGuardar.Enabled = !editando;
            btnEditar.Enabled = editando;
            btnEliminar.Enabled = editando;
        }
        private void LimpiarFormulario()
        {
            _peliculaIdSeleccionada = 0;

            txtTitulo.Clear();
            txtDirector.Clear();
            txtGenero.Clear();
            txtClasificacion.Clear();

            nudDuracion.Value = 90;

            dgvPeliculas.ClearSelection();

            txtTitulo.Focus();

            ActualizarEstadoBotones();
        }

        private void FrmPeliculas_Load_1(object sender, EventArgs e)
        {

        }
    }
}