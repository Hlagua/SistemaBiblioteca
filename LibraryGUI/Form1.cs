using LibraryCore.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryGUI
{
    public partial class Form1 : Form
    {
        private readonly LibraryService _servicio = new LibraryService();

        // Controles principales
        private TabControl tabs;

        // pestaña libros
        private TextBox txtCodigoLibro, txtTituloLibro, txtAutorLibro, txtStockLibro;
        private Button btnRegistrarLibro;
        private DataGridView dgvLibros;

        // pestaña usuarios
        private TextBox txtCodigoUsuario, txtNombreUsuario;
        private Button btnRegistrarUsuario;
        private DataGridView dgvUsuarios;

        // pestaña préstamos
        private TextBox txtCodigoPrestamoLibro, txtCodigoPrestamoUsuario;
        private Button btnPrestar, btnDevolver;
        private DataGridView dgvPrestamosLista;   // lista filtrada de libros disponibles

        private TextBox txtDevUsuario, txtDevLibro;
        private DataGridView dgvDevolucionesLista; // lista filtrada de prestamos sin devolver

        // pestaña consultas
        private TextBox txtConsultaUsuario;
        private DataGridView dgvConsultas;

        public Form1()
        {
            this.Text = "Sistema de Biblioteca – WinForms";
            this.Size = new Size(900, 600);

            CrearControles();
        }

        // ============================================================
        //     MÉTODO PARA MOSTRAR SOLO ERRORES
        // ============================================================

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(this, mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ============================================================
        //         CREACIÓN DE CONTROLES (INTERFAZ)
        // ============================================================

        private void CrearControles()
        {
            tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;

            var tabLibros = new TabPage("Libros");
            var tabUsuarios = new TabPage("Usuarios");
            var tabPrestamos = new TabPage("Préstamos / Devoluciones");
            var tabConsultasPage = new TabPage("Consultas");

            tabs.TabPages.Add(tabLibros);
            tabs.TabPages.Add(tabUsuarios);
            tabs.TabPages.Add(tabPrestamos);
            tabs.TabPages.Add(tabConsultasPage);

            this.Controls.Add(tabs);

            // ----------------------------------------------------
            // PESTAÑA LIBROS
            // ----------------------------------------------------
            txtCodigoLibro = CrearTextbox(tabLibros, "Código:", 20, 20);
            txtTituloLibro = CrearTextbox(tabLibros, "Título:", 20, 60);
            txtAutorLibro = CrearTextbox(tabLibros, "Autor:", 20, 100);
            txtStockLibro = CrearTextbox(tabLibros, "Stock:", 20, 140);

            btnRegistrarLibro = CrearBoton(tabLibros, "Registrar libro", 20, 180);
            btnRegistrarLibro.Click += BtnRegistrarLibro_Click;

            dgvLibros = CrearGrid(tabLibros, 20, 230);

            // ----------------------------------------------------
            // PESTAÑA USUARIOS
            // ----------------------------------------------------
            txtCodigoUsuario = CrearTextbox(tabUsuarios, "Código usuario:", 20, 20);
            txtNombreUsuario = CrearTextbox(tabUsuarios, "Nombre:", 20, 60);

            btnRegistrarUsuario = CrearBoton(tabUsuarios, "Registrar usuario", 20, 100);
            btnRegistrarUsuario.Click += BtnRegistrarUsuario_Click;

            dgvUsuarios = CrearGrid(tabUsuarios, 20, 160);

            // ----------------------------------------------------
            // PESTAÑA PRÉSTAMOS / DEVOLUCIONES
            // ----------------------------------------------------

            // === SECCIÓN PRÉSTAMO ===
            CrearLabel(tabPrestamos, "=== PRÉSTAMO ===", 20, 10, 16, true);

            txtCodigoPrestamoUsuario = CrearTextbox(tabPrestamos, "Usuario:", 20, 40);
            txtCodigoPrestamoLibro = CrearTextbox(tabPrestamos, "Código libro:", 20, 80);

            txtCodigoPrestamoUsuario.TextChanged += (s, e) => FiltrarPrestamos();
            txtCodigoPrestamoLibro.TextChanged += (s, e) => FiltrarPrestamos();

            btnPrestar = CrearBoton(tabPrestamos, "Prestar", 20, 120);
            btnPrestar.Click += BtnPrestar_Click;

            dgvPrestamosLista = CrearGrid(tabPrestamos, 20, 170);

            // === SECCIÓN DEVOLUCIÓN ===
            CrearLabel(tabPrestamos, "=== DEVOLUCIÓN ===", 460, 10, 16, true);

            txtDevUsuario = CrearTextbox(tabPrestamos, "Usuario:", 460, 40);
            txtDevLibro = CrearTextbox(tabPrestamos, "Código libro:", 460, 80);

            txtDevUsuario.TextChanged += (s, e) => FiltrarDevoluciones();
            txtDevLibro.TextChanged += (s, e) => FiltrarDevoluciones();

            btnDevolver = CrearBoton(tabPrestamos, "Devolver", 460, 120);
            btnDevolver.Click += BtnDevolver_Click;

            dgvDevolucionesLista = CrearGrid(tabPrestamos, 460, 170);

            // ----------------------------------------------------
            // PESTAÑA CONSULTAS
            // ----------------------------------------------------
            txtConsultaUsuario = CrearTextbox(tabConsultasPage, "Código usuario:", 20, 20);
            txtConsultaUsuario.TextChanged += (s, e) => RefrescarConsultas();

            dgvConsultas = CrearGrid(tabConsultasPage, 20, 70);

            CargarTablasIniciales();
        }

        private void CargarTablasIniciales()
        {
            RefrescarLibros();
            RefrescarUsuarios();
            FiltrarPrestamos();
            FiltrarDevoluciones();
        }

        // ============================================================
        //                         EVENTOS
        // ============================================================

        private void BtnRegistrarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCodigoLibro.Text) ||
                    string.IsNullOrWhiteSpace(txtTituloLibro.Text) ||
                    string.IsNullOrWhiteSpace(txtAutorLibro.Text) ||
                    string.IsNullOrWhiteSpace(txtStockLibro.Text))
                {
                    MostrarError("Debe llenar todos los campos del libro.");
                    return;
                }

                if (!int.TryParse(txtStockLibro.Text, out int stock))
                {
                    MostrarError("El stock debe ser un número entero.");
                    return;
                }

                _servicio.RegisterBook(
                    txtCodigoLibro.Text,
                    txtTituloLibro.Text,
                    txtAutorLibro.Text,
                    stock
                );

                txtCodigoLibro.Clear();
                txtTituloLibro.Clear();
                txtAutorLibro.Clear();
                txtStockLibro.Clear();

                RefrescarLibros();
                FiltrarPrestamos();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void BtnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCodigoUsuario.Text) ||
                    string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
                {
                    MostrarError("Debe llenar ID y Nombre.");
                    return;
                }

                if (!int.TryParse(txtCodigoUsuario.Text, out int id))
                {
                    MostrarError("El ID debe ser un número.");
                    return;
                }

                _servicio.RegisterUser(id, txtNombreUsuario.Text);

                txtCodigoUsuario.Clear();
                txtNombreUsuario.Clear();

                RefrescarUsuarios();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void BtnPrestar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCodigoPrestamoUsuario.Text, out int usuario))
                {
                    MostrarError("Debe ingresar un ID de usuario válido.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtCodigoPrestamoLibro.Text))
                {
                    MostrarError("Debe ingresar el código del libro.");
                    return;
                }

                _servicio.PrestarLibro(txtCodigoPrestamoLibro.Text, usuario);

                txtCodigoPrestamoLibro.Clear();

                RefrescarLibros();
                FiltrarPrestamos();
                FiltrarDevoluciones();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void BtnDevolver_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtDevUsuario.Text, out int usuario))
                {
                    MostrarError("Debe ingresar un ID de usuario válido.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDevLibro.Text))
                {
                    MostrarError("Debe ingresar el código del libro.");
                    return;
                }

                _servicio.DevolverLibro(txtDevLibro.Text, usuario);

                txtDevLibro.Clear();

                RefrescarLibros();
                FiltrarPrestamos();
                FiltrarDevoluciones();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        // ============================================================
        //                 MÉTODOS AUXILIARES
        // ============================================================

        private void RefrescarLibros()
        {
            dgvLibros.DataSource = null;
            dgvLibros.DataSource = _servicio.ObtenerTodosLosLibros().ToList();
        }

        private void RefrescarUsuarios()
        {
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = _servicio.GetUsers().ToList();
        }

        // --- Filtrar Libros Disponibles para PRESTAR ---
        private void FiltrarPrestamos()
        {
            var libros = _servicio.ObtenerTodosLosLibros().Where(x => x.Stock > 0);

            if (!string.IsNullOrWhiteSpace(txtCodigoPrestamoLibro.Text))
                libros = libros.Where(x => x.Code.Contains(txtCodigoPrestamoLibro.Text));

            dgvPrestamosLista.DataSource = null;
            dgvPrestamosLista.DataSource = libros.ToList();
        }

        // --- Filtrar Préstamos sin devolver para DEVOLVER ---
        private void FiltrarDevoluciones()
        {
            dgvDevolucionesLista.DataSource = null;

            if (!int.TryParse(txtDevUsuario.Text, out int usuario))
                return;

            var prestamos = _servicio.ObtenerPrestamos()
                                     .Where(p => p.CodigoUsuario == usuario &&
                                                 p.FechaDevolucion == null);

            if (!string.IsNullOrWhiteSpace(txtDevLibro.Text))
                prestamos = prestamos.Where(p => p.CodigoLibro.Contains(txtDevLibro.Text));

            dgvDevolucionesLista.DataSource = prestamos.ToList();
        }

        private void RefrescarConsultas()
        {
            dgvConsultas.DataSource = null;

            if (!int.TryParse(txtConsultaUsuario.Text, out int usuario))
                return;

            dgvConsultas.DataSource = _servicio.ObtenerHistorialPorUsuario(usuario).ToList();
        }

        // ============================================================
        //           MÉTODOS PARA CREAR CONTROLES
        // ============================================================

        private Label CrearLabel(Control parent, string texto, int x, int y, int size, bool bold)
        {
            var lbl = new Label()
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular)
            };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private TextBox CrearTextbox(Control parent, string label, int x, int y)
        {
            var lbl = new Label()
            {
                Text = label,
                Location = new Point(x, y),
                AutoSize = true
            };
            parent.Controls.Add(lbl);

            var txt = new TextBox()
            {
                Location = new Point(x + 120, y - 3),
                Width = 200
            };
            parent.Controls.Add(txt);
            return txt;
        }

        private Button CrearBoton(Control parent, string text, int x, int y)
        {
            var btn = new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Width = 150,
                Height = 30
            };
            parent.Controls.Add(btn);
            return btn;
        }

        private DataGridView CrearGrid(Control parent, int x, int y)
        {
            var grid = new DataGridView()
            {
                Location = new Point(x, y),
                Width = 400,
                Height = 300,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            parent.Controls.Add(grid);
            return grid;
        }
    }
}
