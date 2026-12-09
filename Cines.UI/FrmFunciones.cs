using Cines.BLL.Services;
using Cines.Entity;

namespace Cines.UI
{
    public partial class FrmFunciones : Form
    {
        private readonly PaseService _paseService;
        private readonly PeliculaService _peliculaService;
        private readonly SalaService _salaService;

        private int _paseIdSeleccionado = 0;

        public FrmFunciones(
            PaseService paseService,
            PeliculaService peliculaService,
            SalaService salaService)
        {
            InitializeComponent();

            _paseService = paseService;
            _peliculaService = peliculaService;
            _salaService = salaService;

            Load += FrmFunciones_Load;

            btnGuardar.Click += btnGuardar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvFunciones.CellClick += dgvFunciones_CellClick;

            ActualizarEstadoBotones();
        }

        private async void FrmFunciones_Load(object? sender, EventArgs e)
        {
            await CargarPeliculasAsync();
            await CargarSalasAsync();
            await CargarFuncionesAsync();
        }

        private async Task CargarPeliculasAsync()
        {
            try
            {
                var peliculas = await _peliculaService.ObtenerTodasAsync();

                cboPelicula.DataSource = null;
                cboPelicula.DisplayMember = "Titulo";
                cboPelicula.ValueMember = "PeliculaId";
                cboPelicula.DataSource = peliculas;
                cboPelicula.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar películas: " + ex.Message);
            }
        }

        private async Task CargarSalasAsync()
        {
            try
            {
                var salas = await _salaService.ObtenerTodasAsync();

                cboSala.DataSource = null;
                cboSala.DisplayMember = "Nombre";
                cboSala.ValueMember = "SalaId";
                cboSala.DataSource = salas;
                cboSala.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar salas: " + ex.Message);
            }
        }

        private async Task CargarFuncionesAsync()
        {
            try
            {
                var pases = await _paseService.ObtenerTodosAsync();
                var peliculas = await _peliculaService.ObtenerTodasAsync();
                var salas = await _salaService.ObtenerTodasAsync();

                dgvFunciones.DataSource = null;

                dgvFunciones.DataSource = pases.Select(p => new
                {
                    p.PaseId,
                    p.PeliculaId,
                    Pelicula = peliculas
                        .FirstOrDefault(x => x.PeliculaId == p.PeliculaId)?
                        .Titulo ?? "Sin película",
                    p.SalaId,
                    Sala = salas
                        .FirstOrDefault(x => x.SalaId == p.SalaId)?
                        .Nombre ?? "Sin sala",
                    p.FechaHora
                }).ToList();

                dgvFunciones.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar funciones: " + ex.Message);
            }
        }

        private Pase ObtenerDatosFormulario()
        {
            return new Pase
            {
                PaseId = _paseIdSeleccionado,
                PeliculaId = cboPelicula.SelectedValue is int peliculaId
                    ? peliculaId
                    : 0,
                SalaId = cboSala.SelectedValue is int salaId
                    ? salaId
                    : 0,
                FechaHora = dtpFechaHora.Value
            };
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var pase = ObtenerDatosFormulario();
                pase.PaseId = 0;

                await _paseService.AgregarAsync(pase);

                MessageBox.Show("Función guardada correctamente.");

                LimpiarFormulario();
                await CargarFuncionesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar la función: " + ex.Message);
            }
        }

        private async void btnEditar_Click(object? sender, EventArgs e)
        {
            if (_paseIdSeleccionado == 0)
            {
                MessageBox.Show("Selecciona una función.");
                return;
            }

            try
            {
                var pase = ObtenerDatosFormulario();

                await _paseService.ActualizarAsync(pase);

                MessageBox.Show("Función actualizada correctamente.");

                LimpiarFormulario();
                await CargarFuncionesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar la función: " + ex.Message);
            }
        }

        private async void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (_paseIdSeleccionado == 0)
            {
                MessageBox.Show("Selecciona una función.");
                return;
            }

            var respuesta = MessageBox.Show(
                "¿Deseas eliminar esta función?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                await _paseService.EliminarAsync(_paseIdSeleccionado);

                MessageBox.Show("Función eliminada correctamente.");

                LimpiarFormulario();
                await CargarFuncionesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar la función: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void dgvFunciones_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var fila = dgvFunciones.Rows[e.RowIndex];

            _paseIdSeleccionado =
                Convert.ToInt32(fila.Cells["PaseId"].Value);

            cboPelicula.SelectedValue =
                Convert.ToInt32(fila.Cells["PeliculaId"].Value);

            cboSala.SelectedValue =
                Convert.ToInt32(fila.Cells["SalaId"].Value);

            dtpFechaHora.Value =
                Convert.ToDateTime(fila.Cells["FechaHora"].Value);

            ActualizarEstadoBotones();
        }

        private void ActualizarEstadoBotones()
        {
            bool editando = _paseIdSeleccionado > 0;

            btnGuardar.Enabled = !editando;
            btnEditar.Enabled = editando;
            btnEliminar.Enabled = editando;
        }

        private void LimpiarFormulario()
        {
            _paseIdSeleccionado = 0;

            cboPelicula.SelectedIndex = -1;
            cboSala.SelectedIndex = -1;

            dtpFechaHora.Value = DateTime.Now.AddDays(1);

            dgvFunciones.ClearSelection();

            ActualizarEstadoBotones();
        }
    }
}