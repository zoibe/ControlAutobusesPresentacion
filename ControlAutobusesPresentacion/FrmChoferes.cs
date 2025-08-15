using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ControlAutobusesNegocio;

namespace ControlAutobusesPresentacion
{
    public class FrmChoferes : Form
    {
        private readonly Form volverA;
        private readonly string rol;

        private Label lblTitulo;
        private Label lblNombre, lblApellido, lblFecha, lblCedula;
        private TextBox txtNombre, txtApellido, txtCedula;
        private DateTimePicker dtpFecha;
        private Button btnGuardar, btnMostrar, btnVolver, btnLimpiar;
        private DataGridView dgv;

        private readonly ChoferNegocio choferNeg = new ChoferNegocio();

        public FrmChoferes(Form volverA = null, string rol = "")
        {
            this.volverA = volverA;
            this.rol = rol ?? "";
            InitializeComponent();
            CargarChoferes(); 
        }

        private bool EsAdmin() => rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase);

        private void InitializeComponent()
        {
            Color azul = Color.FromArgb(33, 97, 140);
            Font fText = new Font("Segoe UI", 10);

            Text = "Módulo de Choferes";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            ClientSize = new Size(800, 520);

            lblTitulo = new Label
            {
                Text = "Registro de Choferes",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = azul,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblNombre = new Label { Text = "Nombre", AutoSize = true, Font = fText, Location = new Point(20, 60) };
            txtNombre = new TextBox { Font = fText, Location = new Point(100, 58), Width = 200, Enabled = true };

            lblApellido = new Label { Text = "Apellido", AutoSize = true, Font = fText, Location = new Point(320, 60) };
            txtApellido = new TextBox { Font = fText, Location = new Point(395, 58), Width = 200, Enabled = true };

            lblFecha = new Label { Text = "F. Nac.", AutoSize = true, Font = fText, Location = new Point(20, 100) };
            dtpFecha = new DateTimePicker { Font = fText, Location = new Point(100, 98), Width = 200, Format = DateTimePickerFormat.Short, Enabled = true };

            lblCedula = new Label { Text = "Cédula", AutoSize = true, Font = fText, Location = new Point(320, 100) };
            txtCedula = new TextBox { Font = fText, Location = new Point(395, 98), Width = 200, Enabled = true };

            btnGuardar = new Button
            {
                Text = "Guardar",
                Font = fText,
                BackColor = azul,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(620, 56),
                Size = new Size(150, 30)
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += (s, e) => GuardarChofer();

            btnMostrar = new Button
            {
                Text = "Mostrar",
                Font = fText,
                BackColor = azul,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(620, 96),
                Size = new Size(150, 30)
            };
            btnMostrar.FlatAppearance.BorderSize = 0;
            btnMostrar.Click += (s, e) => CargarChoferes();

            btnLimpiar = new Button
            {
                Text = "Limpiar",
                Font = fText,
                BackColor = Color.Gainsboro,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(620, 136),
                Size = new Size(150, 30)
            };
            btnLimpiar.Click += (s, e) => LimpiarCampos();

            dgv = new DataGridView
            {
                Location = new Point(20, 180),
                Size = new Size(750, 280),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            
            btnVolver = new Button
            {
                Text = "Volver",
                Font = fText,
                BackColor = Color.DimGray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 30),
                Location = new Point(20, ClientSize.Height - 40) 
            };
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Click += (s, e) => { volverA?.Show(); Close(); };

            Controls.AddRange(new Control[]
            {
                lblTitulo, lblNombre, txtNombre, lblApellido, txtApellido,
                lblFecha, dtpFecha, lblCedula, txtCedula,
                btnGuardar, btnMostrar, btnLimpiar, dgv, btnVolver
            });
        }

        private void GuardarChofer()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                MessageBox.Show("Complete Nombre, Apellido y Cédula.");
                return;
            }

            try
            {
                choferNeg.InsertarChofer(txtNombre.Text.Trim(), txtApellido.Text.Trim(), dtpFecha.Value.Date, txtCedula.Text.Trim());
                MessageBox.Show("Chofer registrado.");
                CargarChoferes();
                LimpiarCampos();
                txtNombre.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void CargarChoferes()
        {
            try
            {
                dgv.DataSource = choferNeg.ObtenerChoferes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtCedula.Clear();
            dtpFecha.Value = DateTime.Today.AddYears(-18);
        }
    }
}

