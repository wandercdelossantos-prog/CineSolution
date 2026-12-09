using Cines.BLL.Services;
using Cines.Entity;

namespace Cines.UI
{
    public partial class FrmTarifas : Form
    {
        private readonly TarifaService _tarifaService;
        private readonly CineService _cineService;

        private int _tarifaIdSeleccionada = 0;

        public FrmTarifas(
            TarifaService tarifaService,
            CineService cineService)
        {
            InitializeComponent();

            _tarifaService = tarifaService;
            _cineService = cineService;

            Load += FrmTarifas_Load;

            btnGuardar.Click += btnGuardar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvTarifas.CellClick += dgvTarifas_CellClick;

            ActualizarEstadoBotones();
        }

        private async void FrmTarifas_Load(object? sender, EventArgs e)
        {
            await CargarCinesAsync();
            await CargarTarifasAsync();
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

        private async Task CargarTarifasAsync()
        {
            try
            {
                var tarifas = await _tarifaService.ObtenerTodasAsync();
                var cines = await _cineService.ObtenerTodosAsync();

                dgvTarifas.DataSource = null;

                dgvTarifas.DataSource = tarifas.Select(t => new
                {
                    t.TarifaId,
                    t.CineId,
                    Cine = cines
                        .FirstOrDefault(c => c.CineId == t.CineId)?
                        .Nombre ?? "Sin cine",
                    t.Tipo,
                    t.Precio
                }).ToList();

                dgvTarifas.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las tarifas: " + ex.Message);
            }
        }

        private Tarifa ObtenerDatosFormulario()
        {
            return new Tarifa
            {
                TarifaId = _tarifaIdSeleccionada,
                CineId = cboCine.SelectedValue is int cineId
                    ? cineId
                    : 0,
                Tipo = txtTipo.Text.Trim(),
                Precio = nudPrecio.Value
            };
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var tarifa = ObtenerDatosFormulario();

                tarifa.TarifaId = 0;

                await _tarifaService.AgregarAsync(tarifa);

                MessageBox.Show("Tarifa guardada correctamente.");

                LimpiarFormulario();

                await CargarTarifasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar la tarifa: " + ex.Message);
            }
        }

        private async void btnEditar_Click(object? sender, EventArgs e)
        {
            if (_tarifaIdSeleccionada == 0)
            {
                MessageBox.Show("Selecciona una tarifa.");
                return;
            }

            try
            {
                var tarifa = ObtenerDatosFormulario();

                await _tarifaService.ActualizarAsync(tarifa);

                MessageBox.Show("Tarifa actualizada correctamente.");

                LimpiarFormulario();

                await CargarTarifasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar la tarifa: " + ex.Message);
            }
        }

        private async void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (_tarifaIdSeleccionada == 0)
            {
                MessageBox.Show("Selecciona una tarifa.");
                return;
            }

            var respuesta = MessageBox.Show(
                "¿Deseas eliminar esta tarifa?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                await _tarifaService.EliminarAsync(
                    _tarifaIdSeleccionada);

                MessageBox.Show("Tarifa eliminada correctamente.");

                LimpiarFormulario();

                await CargarTarifasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar la tarifa: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void dgvTarifas_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var fila = dgvTarifas.Rows[e.RowIndex];

            _tarifaIdSeleccionada =
                Convert.ToInt32(fila.Cells["TarifaId"].Value);

            cboCine.SelectedValue =
                Convert.ToInt32(fila.Cells["CineId"].Value);

            txtTipo.Text =
                fila.Cells["Tipo"].Value?.ToString() ?? "";

            nudPrecio.Value =
                Convert.ToDecimal(fila.Cells["Precio"].Value);

            ActualizarEstadoBotones();
        }

        private void ActualizarEstadoBotones()
        {
            bool editando = _tarifaIdSeleccionada > 0;

            btnGuardar.Enabled = !editando;
            btnEditar.Enabled = editando;
            btnEliminar.Enabled = editando;
        }

        private void LimpiarFormulario()
        {
            _tarifaIdSeleccionada = 0;

            cboCine.SelectedIndex = -1;

            txtTipo.Clear();

            nudPrecio.Value = 350;

            dgvTarifas.ClearSelection();

            txtTipo.Focus();

            ActualizarEstadoBotones();
        }
    }
}