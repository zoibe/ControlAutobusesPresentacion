using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ControlAutobusesNegocio;

namespace ControlAutobusesPresentacion
{
    public class FrmRutas : Form
    {
        private readonly Form volverA;
        private readonly string rol;

        private Label lblTitulo, lblRuta;
        private TextBox txtRuta;
        private Button btnAgregar, btnMostrar, btnSembrar, btnVolver;
        private DataGridView dgv;

        private readonly RutaNegocio rutaNeg = new RutaNegocio();

        public FrmRutas(Form volverA = null, string rol = "")
        {
            this.volverA = volverA;
            this.rol = rol ?? "";
            InitializeComponent();
            CargarRutas();
        }

        private void InitializeComponent()
        {
            Color azul = Color.FromArgb(33, 97, 140);
            Font fText = new Font("Segoe UI", 10);

            Text = "Módulo de Rutas";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            ClientSize = new Size(700, 480);

            lblTitulo = new Label
            {
                Text = "Registro de Rutas",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = azul,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblRuta = new Label { Text = "Ruta:", Font = fText, AutoSize = true, Location = new Point(20, 60) };
            txtRuta = new TextBox { Font = fText, Location = new Point(70, 58), Width = 380, Enabled = true };

            btnAgregar = new Button { Text = "Agregar", Font = fText, BackColor = azul, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(470, 56), Size = new Size(90, 30) };
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.Click += (s, e) => AgregarRuta();

            btnMostrar = new Button { Text = "Mostrar", Font = fText, BackColor = azul, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(570, 56), Size = new Size(90, 30) };
            btnMostrar.FlatAppearance.BorderSize = 0;
            btnMostrar.Click += (s, e) => CargarRutas();

            btnSembrar = new Button { Text = "Agregar Predeterminadas", Font = fText, BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Location = new Point(20, 96), Size = new Size(200, 30) };
            btnSembrar.Click += (s, e) => SembrarRutas();

            dgv = new DataGridView { Location = new Point(20, 140), Size = new Size(640, 270), ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };

            btnVolver = new Button { Text = "Volver", Font = fText, BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(20, 420), Size = new Size(100, 30) };
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Click += (s, e) => { volverA?.Show(); Close(); };

            Controls.AddRange(new Control[] { lblTitulo, lblRuta, txtRuta, btnAgregar, btnMostrar, btnSembrar, dgv, btnVolver });
        }

        private void AgregarRuta()
        {
            if (string.IsNullOrWhiteSpace(txtRuta.Text))
            {
                MessageBox.Show("Ingrese el nombre de la ruta.");
                return;
            }

            try
            {
                rutaNeg.InsertarRuta(txtRuta.Text.Trim());
                MessageBox.Show("Ruta agregada.");
                CargarRutas(); 
                txtRuta.Clear();
                txtRuta.Focus(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
            }
        }

        private void CargarRutas()
        {
            try
            {
                dgv.DataSource = rutaNeg.ObtenerRutas(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }

        private void SembrarRutas()
        {
            string[] predeterminadas = { "Ruta 1", "Ruta 2", "Ruta 3" };
            foreach (var r in predeterminadas)
                rutaNeg.InsertarRuta(r);
            CargarRutas();
        }
    }
}
