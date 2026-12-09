using Cines.BLL.Services;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Cines.UI
{
    public partial class FrmCartelera : Form
    {
        private readonly CineService _cineService;
        private readonly PeliculaService _peliculaService;
        private readonly SalaService _salaService;
        private readonly PaseService _paseService;
        private readonly TarifaService _tarifaService;
        private readonly PeliculaActorService _relacionService;

        private ComboBox cboConsulta = new();
        private ComboBox cboFiltro = new();
        private Button btnBuscar = new();
        private Button btnMostrarTodo = new();
        private DataGridView dgvResultados = new();
        private Label lblResultados = new();

        public FrmCartelera(
            CineService cineService,
            PeliculaService peliculaService,
            SalaService salaService,
            PaseService paseService,
            TarifaService tarifaService,
            PeliculaActorService relacionService)
        {
            InitializeComponent();

            _cineService = cineService;
            _peliculaService = peliculaService;
            _salaService = salaService;
            _paseService = paseService;
            _tarifaService = tarifaService;
            _relacionService = relacionService;

            ConfigurarFormulario();

            Load += FrmCartelera_Load;
        }

        private void ConfigurarFormulario()
        {
            Text = "CineSolution - Cartelera y Consultas";
            Size = new Size(1050, 680);
            StartPosition = FormStartPosition.CenterScreen;

            var titulo = new Label
            {
                Text = "CARTELERA Y CONSULTAS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.MidnightBlue,
                AutoSize = true,
                Location = new Point(30, 25)
            };

            var lblConsulta = new Label
            {
                Text = "Tipo de consulta:",
                Location = new Point(30, 110),
                AutoSize = true
            };

            cboConsulta.Location = new Point(170, 105);
            cboConsulta.Size = new Size(350, 30);
            cboConsulta.DropDownStyle = ComboBoxStyle.DropDownList;

            cboConsulta.Items.AddRange(new object[]
            {
                "Películas por cine",
                "Cines y horarios por película",
                "Películas por género",
                "Información de películas y actores",
                "Tarifas por cine"
            });

            cboConsulta.SelectedIndexChanged +=
                cboConsulta_SelectedIndexChanged;

            var lblFiltro = new Label
            {
                Text = "Seleccionar:",
                Location = new Point(30, 165),
                AutoSize = true
            };

            cboFiltro.Location = new Point(170, 160);
            cboFiltro.Size = new Size(350, 30);
            cboFiltro.DropDownStyle = ComboBoxStyle.DropDownList;

            btnBuscar.Text = "Buscar";
            btnBuscar.Location = new Point(550, 105);
            btnBuscar.Size = new Size(120, 35);
            btnBuscar.Click += btnBuscar_Click;

            btnMostrarTodo.Text = "Mostrar todo";
            btnMostrarTodo.Location = new Point(690, 105);
            btnMostrarTodo.Size = new Size(140, 35);
            btnMostrarTodo.Click += btnMostrarTodo_Click;

            lblResultados.Text = "Resultados:";
            lblResultados.Location = new Point(30, 230);
            lblResultados.AutoSize = true;
            lblResultados.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            dgvResultados.Location = new Point(30, 270);
            dgvResultados.Size = new Size(970, 330);

            dgvResultados.ReadOnly = true;
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.MultiSelect = false;

            dgvResultados.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvResultados.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            Controls.AddRange(new Control[]
            {
                titulo,
                lblConsulta,
                cboConsulta,
                lblFiltro,
                cboFiltro,
                btnBuscar,
                btnMostrarTodo,
                lblResultados,
                dgvResultados
            });
        }

        private void FrmCartelera_Load(
            object? sender, EventArgs e)
        {
            cboConsulta.SelectedIndex = 0;
        }

        private async void cboConsulta_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            await CargarFiltrosAsync();
        }

        private async Task CargarFiltrosAsync()
        {
            try
            {
                cboFiltro.DataSource = null;
                cboFiltro.Items.Clear();

                switch (cboConsulta.SelectedIndex)
                {
                    case 0:
                    case 4:
                        var cines = await _cineService.ObtenerTodosAsync();

                        cboFiltro.DisplayMember = "Nombre";
                        cboFiltro.ValueMember = "CineId";
                        cboFiltro.DataSource = cines;
                        break;

                    case 1:
                    case 3:
                        var peliculas =
                            await _peliculaService.ObtenerTodasAsync();

                        cboFiltro.DisplayMember = "Titulo";
                        cboFiltro.ValueMember = "PeliculaId";
                        cboFiltro.DataSource = peliculas;
                        break;

                    case 2:
                        var lista =
                            await _peliculaService.ObtenerTodasAsync();

                        var generos = lista
                            .Select(p => p.Genero)
                            .Where(g => !string.IsNullOrWhiteSpace(g))
                            .Distinct()
                            .OrderBy(g => g)
                            .ToArray();

                        cboFiltro.Items.AddRange(generos);
                        break;
                }

                cboFiltro.SelectedIndex = -1;
                dgvResultados.DataSource = null;
                lblResultados.Text = "Resultados:";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar filtros: " + ex.Message);
            }
        }

        private async void btnBuscar_Click(
            object? sender, EventArgs e)
        {
            if (cboFiltro.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona un valor para consultar.");
                return;
            }

            await EjecutarConsultaAsync(false);
        }

        private async void btnMostrarTodo_Click(
            object? sender, EventArgs e)
        {
            await EjecutarConsultaAsync(true);
        }

        private async Task EjecutarConsultaAsync(bool mostrarTodo)
        {
            try
            {
                var peliculas =
                    await _peliculaService.ObtenerTodasAsync();

                var cines =
                    await _cineService.ObtenerTodosAsync();

                var salas =
                    await _salaService.ObtenerTodasAsync();

                var pases =
                    await _paseService.ObtenerTodosAsync();

                int id = cboFiltro.SelectedValue is int valor
                    ? valor
                    : 0;

                dgvResultados.DataSource = null;

                switch (cboConsulta.SelectedIndex)
                {
                    case 0:
                        var porCine =
                            from pase in pases
                            join sala in salas
                                on pase.SalaId equals sala.SalaId
                            join cine in cines
                                on sala.CineId equals cine.CineId
                            join pelicula in peliculas
                                on pase.PeliculaId equals pelicula.PeliculaId
                            where mostrarTodo || cine.CineId == id
                            select new
                            {
                                Cine = cine.Nombre,
                                Pelicula = pelicula.Titulo,
                                Sala = sala.Nombre,
                                pase.FechaHora
                            };

                        dgvResultados.DataSource = porCine.ToList();
                        break;

                    case 1:
                        var porPelicula =
                            from pase in pases
                            join pelicula in peliculas
                                on pase.PeliculaId equals pelicula.PeliculaId
                            join sala in salas
                                on pase.SalaId equals sala.SalaId
                            join cine in cines
                                on sala.CineId equals cine.CineId
                            where mostrarTodo ||
                                  pelicula.PeliculaId == id
                            select new
                            {
                                Pelicula = pelicula.Titulo,
                                Cine = cine.Nombre,
                                Sala = sala.Nombre,
                                pase.FechaHora
                            };

                        dgvResultados.DataSource = porPelicula.ToList();
                        break;

                    case 2:
                        var porGenero = peliculas
                            .Where(p => mostrarTodo ||
                                p.Genero == cboFiltro.Text)
                            .Select(p => new
                            {
                                p.Titulo,
                                p.Genero,
                                p.Director,
                                p.Clasificacion,
                                p.DuracionMinutos
                            })
                            .ToList();

                        dgvResultados.DataSource = porGenero;
                        break;

                    case 3:
                        var relaciones =
                            await _relacionService.ObtenerTodosAsync();

                        var informacion =
                            from pelicula in peliculas
                            join relacion in relaciones
                                on pelicula.PeliculaId
                                equals relacion.PeliculaId
                                into reparto
                            from relacion in reparto.DefaultIfEmpty()
                            where mostrarTodo ||
                                  pelicula.PeliculaId == id
                            select new
                            {
                                pelicula.Titulo,
                                pelicula.Director,
                                pelicula.Genero,
                                pelicula.Clasificacion,
                                pelicula.DuracionMinutos,
                                Actor = relacion?.Actor?.Nombre
                                    ?? "Sin actores asociados"
                            };

                        dgvResultados.DataSource =
                            informacion.ToList();
                        break;

                    case 4:
                        var tarifas =
                            await _tarifaService.ObtenerTodasAsync();

                        var porTarifa =
                            from tarifa in tarifas
                            join cine in cines
                                on tarifa.CineId equals cine.CineId
                            where mostrarTodo || cine.CineId == id
                            select new
                            {
                                Cine = cine.Nombre,
                                tarifa.Tipo,
                                tarifa.Precio
                            };

                        dgvResultados.DataSource = porTarifa.ToList();
                        break;
                }

                lblResultados.Text =
                    $"Resultados encontrados: {dgvResultados.Rows.Count}";

                dgvResultados.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al realizar la consulta: " + ex.Message);
            }
        }
    }
}