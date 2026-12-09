using Cines.BLL.Services;
using System.ComponentModel;

namespace Cines.UI
{
    public partial class FrmPeliculaActores : Form
    {
        private readonly PeliculaActorService _relacionService;
        private readonly PeliculaService _peliculaService;
        private readonly ActorService _actorService;

        private ComboBox cboPelicula = new();
        private ComboBox cboActor = new();
        private Button btnAsociar = new();
        private Button btnEliminar = new();
        private DataGridView dgvRelaciones = new();

        public FrmPeliculaActores(
            PeliculaActorService relacionService,
            PeliculaService peliculaService,
            ActorService actorService)
        {
            InitializeComponent();

            _relacionService = relacionService;
            _peliculaService = peliculaService;
            _actorService = actorService;

            ConfigurarFormulario();

            Load += FrmPeliculaActores_Load;
        }

        private void ConfigurarFormulario()
        {
            Text = "Películas y Actores";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;

            var titulo = new Label
            {
                Text = "ASOCIACIÓN DE PELÍCULAS Y ACTORES",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.MidnightBlue,
                AutoSize = true,
                Location = new Point(25, 20)
            };

            var lblPelicula = new Label
            {
                Text = "Película:",
                Location = new Point(30, 100),
                AutoSize = true
            };

            cboPelicula.Location = new Point(150, 95);
            cboPelicula.Size = new Size(300, 27);
            cboPelicula.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblActor = new Label
            {
                Text = "Actor:",
                Location = new Point(30, 150),
                AutoSize = true
            };

            cboActor.Location = new Point(150, 145);
            cboActor.Size = new Size(300, 27);
            cboActor.DropDownStyle = ComboBoxStyle.DropDownList;

            btnAsociar.Text = "Asociar";
            btnAsociar.Location = new Point(30, 210);
            btnAsociar.Size = new Size(120, 35);
            btnAsociar.Click += btnAsociar_Click;

            btnEliminar.Text = "Eliminar asociación";
            btnEliminar.Location = new Point(170, 210);
            btnEliminar.Size = new Size(160, 35);
            btnEliminar.Click += btnEliminar_Click;

            dgvRelaciones.Location = new Point(30, 280);
            dgvRelaciones.Size = new Size(820, 240);
            dgvRelaciones.ReadOnly = true;
            dgvRelaciones.AllowUserToAddRows = false;
            dgvRelaciones.AllowUserToDeleteRows = false;
            dgvRelaciones.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvRelaciones.MultiSelect = false;
            dgvRelaciones.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            Controls.AddRange(new Control[]
            {
                titulo,
                lblPelicula,
                cboPelicula,
                lblActor,
                cboActor,
                btnAsociar,
                btnEliminar,
                dgvRelaciones
            });
        }

        private async void FrmPeliculaActores_Load(
            object? sender, EventArgs e)
        {
            await CargarDatosAsync();
        }

        private async Task CargarDatosAsync()
        {
            try
            {
                var peliculas = await _peliculaService.ObtenerTodasAsync();
                var actores = await _actorService.ObtenerTodosAsync();

                cboPelicula.DataSource = peliculas;
                cboPelicula.DisplayMember = "Titulo";
                cboPelicula.ValueMember = "PeliculaId";
                cboPelicula.SelectedIndex = -1;

                cboActor.DataSource = actores;
                cboActor.DisplayMember = "Nombre";
                cboActor.ValueMember = "ActorId";
                cboActor.SelectedIndex = -1;

                await CargarRelacionesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async Task CargarRelacionesAsync()
        {
            var relaciones = await _relacionService.ObtenerTodosAsync();

            dgvRelaciones.DataSource = null;

            dgvRelaciones.DataSource = relaciones.Select(r => new
            {
                r.PeliculaId,
                Pelicula = r.Pelicula.Titulo,
                r.ActorId,
                Actor = r.Actor.Nombre
            }).ToList();

            dgvRelaciones.ClearSelection();
        }

        private async void btnAsociar_Click(
            object? sender, EventArgs e)
        {
            if (cboPelicula.SelectedValue is not int peliculaId ||
                cboActor.SelectedValue is not int actorId)
            {
                MessageBox.Show("Selecciona una película y un actor.");
                return;
            }

            try
            {
                await _relacionService.AgregarAsync(peliculaId, actorId);

                MessageBox.Show("Actor asociado correctamente.");

                await CargarRelacionesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnEliminar_Click(
            object? sender, EventArgs e)
        {
            if (dgvRelaciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una asociación.");
                return;
            }

            var fila = dgvRelaciones.SelectedRows[0];

            int peliculaId =
                Convert.ToInt32(fila.Cells["PeliculaId"].Value);

            int actorId =
                Convert.ToInt32(fila.Cells["ActorId"].Value);

            var respuesta = MessageBox.Show(
                "¿Deseas eliminar esta asociación?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                await _relacionService.EliminarAsync(
                    peliculaId, actorId);

                MessageBox.Show("Asociación eliminada.");

                await CargarRelacionesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}