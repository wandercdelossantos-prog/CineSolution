using Cines.BLL.Services;
using Cines.Entity;

namespace Cines.UI
{
    public partial class FrmCines : Form
    {
        private readonly CineService _cineService;

        private int _cineIdSeleccionado = 0;

        public FrmCines(CineService cineService)
        {
            InitializeComponent();

            _cineService = cineService;

            Load += FrmCines_Load;

            btnGuardar.Click += btnGuardar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvCines.CellClick += dgvCines_CellClick;

            ActualizarEstadoBotones();
        }

        private async void FrmCines_Load(object? sender, EventArgs e)
        {
            await CargarCinesAsync();
        }

        private async Task CargarCinesAsync()
        {
            try
            {
                var cines = await _cineService.ObtenerTodosAsync();

                dgvCines.DataSource = null;

                dgvCines.DataSource = cines.Select(c => new
                {
                    c.CineId,
                    c.Nombre,
                    c.Calle,
                    c.Numero,
                    c.Telefono
                }).ToList();

                dgvCines.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los cines: " + ex.Message);
            }
        }

        private Cine ObtenerDatosFormulario()
        {
            return new Cine
            {
                CineId = _cineIdSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Calle = txtCalle.Text.Trim(),
                Numero = txtNumero.Text.Trim(),
                Telefono = txtTelefono.Text.Trim()
            };
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var cine = ObtenerDatosFormulario();

                cine.CineId = 0;

                await _cineService.AgregarAsync(cine);

                MessageBox.Show("Cine guardado correctamente.");

                LimpiarFormulario();

                await CargarCinesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar el cine: " + ex.Message);
            }
        }

        private async void btnEditar_Click(object? sender, EventArgs e)
        {
            if (_cineIdSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un cine.");
                return;
            }

            try
            {
                var cine = ObtenerDatosFormulario();

                await _cineService.ActualizarAsync(cine);

                MessageBox.Show("Cine actualizado correctamente.");

                LimpiarFormulario();

                await CargarCinesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar el cine: " + ex.Message);
            }
        }

        private async void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (_cineIdSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un cine.");
                return;
            }

            var respuesta = MessageBox.Show(
                "¿Deseas eliminar este cine?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                await _cineService.EliminarAsync(
                    _cineIdSeleccionado);

                MessageBox.Show("Cine eliminado correctamente.");

                LimpiarFormulario();

                await CargarCinesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar el cine. " +
                    "Puede tener salas o tarifas asociadas.\n\n" +
                    ex.Message);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void dgvCines_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var fila = dgvCines.Rows[e.RowIndex];

            _cineIdSeleccionado =
                Convert.ToInt32(fila.Cells["CineId"].Value);

            txtNombre.Text =
                fila.Cells["Nombre"].Value?.ToString() ?? "";

            txtCalle.Text =
                fila.Cells["Calle"].Value?.ToString() ?? "";

            txtNumero.Text =
                fila.Cells["Numero"].Value?.ToString() ?? "";

            txtTelefono.Text =
                fila.Cells["Telefono"].Value?.ToString() ?? "";

            ActualizarEstadoBotones();
        }

        private void ActualizarEstadoBotones()
        {
            bool editando = _cineIdSeleccionado > 0;

            btnGuardar.Enabled = !editando;
            btnEditar.Enabled = editando;
            btnEliminar.Enabled = editando;
        }

        private void LimpiarFormulario()
        {
            _cineIdSeleccionado = 0;

            txtNombre.Clear();
            txtCalle.Clear();
            txtNumero.Clear();
            txtTelefono.Clear();

            dgvCines.ClearSelection();

            txtNombre.Focus();

            ActualizarEstadoBotones();
        }
    }
}