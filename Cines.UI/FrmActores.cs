using Cines.BLL.Services;
using Cines.Entity;

namespace Cines.UI
{
    public partial class FrmActores : Form
    {
        private readonly ActorService _actorService;

        private int _actorIdSeleccionado = 0;

        public FrmActores(ActorService actorService)
        {
            InitializeComponent();

            _actorService = actorService;

            Load += FrmActores_Load;

            btnGuardar.Click += btnGuardar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvActores.CellClick += dgvActores_CellClick;

            ActualizarEstadoBotones();
        }

        private async void FrmActores_Load(object? sender, EventArgs e)
        {
            await CargarActoresAsync();
        }

        private async Task CargarActoresAsync()
        {
            try
            {
                var actores = await _actorService.ObtenerTodosAsync();

                dgvActores.DataSource = null;

                dgvActores.DataSource = actores.Select(a => new
                {
                    a.ActorId,
                    a.Nombre
                }).ToList();

                dgvActores.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los actores: " + ex.Message);
            }
        }

        private Actor ObtenerDatosFormulario()
        {
            return new Actor
            {
                ActorId = _actorIdSeleccionado,
                Nombre = txtNombre.Text.Trim()
            };
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var actor = ObtenerDatosFormulario();

                actor.ActorId = 0;

                await _actorService.AgregarAsync(actor);

                MessageBox.Show("Actor guardado correctamente.");

                LimpiarFormulario();

                await CargarActoresAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar el actor: " + ex.Message);
            }
        }

        private async void btnEditar_Click(object? sender, EventArgs e)
        {
            if (_actorIdSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un actor.");
                return;
            }

            try
            {
                var actor = ObtenerDatosFormulario();

                await _actorService.ActualizarAsync(actor);

                MessageBox.Show("Actor actualizado correctamente.");

                LimpiarFormulario();

                await CargarActoresAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar el actor: " + ex.Message);
            }
        }

        private async void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (_actorIdSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un actor.");
                return;
            }

            var respuesta = MessageBox.Show(
                "¿Deseas eliminar este actor?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                await _actorService.EliminarAsync(
                    _actorIdSeleccionado);

                MessageBox.Show("Actor eliminado correctamente.");

                LimpiarFormulario();

                await CargarActoresAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar el actor. " +
                    "Puede tener películas asociadas.\n\n" +
                    ex.Message);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void dgvActores_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var fila = dgvActores.Rows[e.RowIndex];

            _actorIdSeleccionado =
                Convert.ToInt32(fila.Cells["ActorId"].Value);

            txtNombre.Text =
                fila.Cells["Nombre"].Value?.ToString() ?? "";

            ActualizarEstadoBotones();
        }

        private void ActualizarEstadoBotones()
        {
            bool editando = _actorIdSeleccionado > 0;

            btnGuardar.Enabled = !editando;
            btnEditar.Enabled = editando;
            btnEliminar.Enabled = editando;
        }

        private void LimpiarFormulario()
        {
            _actorIdSeleccionado = 0;

            txtNombre.Clear();

            dgvActores.ClearSelection();

            txtNombre.Focus();

            ActualizarEstadoBotones();
        }
    }
}