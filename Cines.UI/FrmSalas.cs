using Cines.BLL.Services;
using Cines.Entity;

namespace Cines.UI
{
    public partial class FrmSalas : Form
    {
        private readonly SalaService _salaService;
        private readonly CineService _cineService;

        private int _salaIdSeleccionada = 0;

        public FrmSalas(
            SalaService salaService,
            CineService cineService)
        {
            InitializeComponent();

            _salaService = salaService;
            _cineService = cineService;

            btnGuardar.Click += btnGuardar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvSalas.CellClick += dgvSalas_CellClick;

            ActualizarEstadoBotones();
        }

        private async void FrmSalas_Load(object sender, EventArgs e)
        {
            await CargarCinesAsync();
            await CargarSalasAsync();
        }

        private async Task CargarCinesAsync()
        {
            try
            {
                var cines = await _cineService.ObtenerTodosAsync();

                cboCine.DataSource = null;

                cboCine.DisplayMember = "Nombre";
                cboCine.ValueMember = "CineId";
                cboCine.DataSource = cines;

                cboCine.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los cines: " + ex.Message);
            }
        }

        private async Task CargarSalasAsync()
        {
            try
            {
                var salas = await _salaService.ObtenerTodasAsync();

                var cines = await _cineService.ObtenerTodosAsync();

                dgvSalas.DataSource = null;

                dgvSalas.DataSource = salas.Select(s => new
                {
                    s.SalaId,
                    s.Nombre,
                    s.Capacidad,
                    s.CineId,
                    Cine = cines
                        .FirstOrDefault(c => c.CineId == s.CineId)?
                        .Nombre ?? "Sin cine"
                }).ToList();

                dgvSalas.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las salas: " + ex.Message);
            }
        }

        private Sala ObtenerDatosFormulario()
        {
            return new Sala
            {
                SalaId = _salaIdSeleccionada,
                Nombre = txtNombre.Text.Trim(),
                Capacidad = (int)nudCapacidad.Value,
                CineId = cboCine.SelectedValue is int cineId
                    ? cineId
                    : 0
            };
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var sala = ObtenerDatosFormulario();

                sala.SalaId = 0;

                await _salaService.AgregarAsync(sala);

                MessageBox.Show("Sala guardada correctamente.");

                LimpiarFormulario();

                await CargarSalasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar la sala: " + ex.Message);
            }
        }

        private async void btnEditar_Click(object? sender, EventArgs e)
        {
            if (_salaIdSeleccionada == 0)
            {
                MessageBox.Show("Selecciona una sala.");
                return;
            }

            try
            {
                var sala = ObtenerDatosFormulario();

                await _salaService.ActualizarAsync(sala);

                MessageBox.Show("Sala actualizada correctamente.");

                LimpiarFormulario();

                await CargarSalasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar la sala: " + ex.Message);
            }
        }

        private async void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (_salaIdSeleccionada == 0)
            {
                MessageBox.Show("Selecciona una sala.");
                return;
            }

            var respuesta = MessageBox.Show(
                "¿Deseas eliminar esta sala?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                await _salaService.EliminarAsync(
                    _salaIdSeleccionada);

                MessageBox.Show("Sala eliminada correctamente.");

                LimpiarFormulario();

                await CargarSalasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar la sala. " +
                    "Puede tener funciones asociadas.\n\n" +
                    ex.Message);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void dgvSalas_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var fila = dgvSalas.Rows[e.RowIndex];

            _salaIdSeleccionada =
                Convert.ToInt32(fila.Cells["SalaId"].Value);

            txtNombre.Text =
                fila.Cells["Nombre"].Value?.ToString() ?? "";

            nudCapacidad.Value =
                Convert.ToDecimal(fila.Cells["Capacidad"].Value);

            cboCine.SelectedValue =
                Convert.ToInt32(fila.Cells["CineId"].Value);

            ActualizarEstadoBotones();
        }

        private void ActualizarEstadoBotones()
        {
            bool editando = _salaIdSeleccionada > 0;

            btnGuardar.Enabled = !editando;
            btnEditar.Enabled = editando;
            btnEliminar.Enabled = editando;
        }

        private void LimpiarFormulario()
        {
            _salaIdSeleccionada = 0;

            txtNombre.Clear();

            nudCapacidad.Value = 100;

            cboCine.SelectedIndex = -1;

            dgvSalas.ClearSelection();

            txtNombre.Focus();

            ActualizarEstadoBotones();
        }
    }
}