using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ControlAutobusesNegocio;

namespace ControlAutobusesPresentacion
{
    public class FrmAutobuses : Form
    {
        private readonly Form volverA;
        private readonly string rol;

        private Label lblTitulo, lblMarca, lblModelo, lblPlaca, lblColor, lblAnio;
        private TextBox txtMarca, txtModelo, txtPlaca, txtColor, txtAnio;
        private Button btnGuardar, btnMostrar, btnLimpiar, btnVolver;
        private DataGridView dgv;

        private readonly AutobusNegocio autobusNeg = new AutobusNegocio();

        public FrmAutobuses(Form volverA = null, string rol = "")
        {
            this.volverA = volverA;
            this.rol = rol ?? "";
            InitializeComponent();
            CargarAutobuses(); 
        }

        private void InitializeComponent()
        {
            Color azul = Color.FromArgb(33, 97, 140);
            Font fText = new Font("Segoe UI", 10);

            Text = "Módulo de Autobuses";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            ClientSize = new Size(800, 520);

            lblTitulo = new Label
            {
                Text = "Registro de Autobuses",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = azul,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblMarca = new Label { Text = "Marca", Font = fText, AutoSize = true, Location = new Point(20, 60) };
            txtMarca = new TextBox { Font = fText, Location = new Point(80, 58), Width = 150 };

            lblModelo = new Label { Text = "Modelo", Font = fText, AutoSize = true, Location = new Point(250, 60) };
            txtModelo = new TextBox { Font = fText, Location = new Point(310, 58), Width = 150 };

            lblPlaca = new Label { Text = "Placa", Font = fText, AutoSize = true, Location = new Point(480, 60) };
            txtPlaca = new TextBox { Font = fText, Location = new Point(540, 58), Width = 150 };

            lblColor = new Label { Text = "Color", Font = fText, AutoSize = true, Location = new Point(20, 100) };
            txtColor = new TextBox { Font = fText, Location = new Point(80, 98), Width = 150 };

            lblAnio = new Label { Text = "Año", Font = fText, AutoSize = true, Location = new Point(250, 100) };
            txtAnio = new TextBox { Font = fText, Location = new Point(310, 98), Width = 150 };

            btnGuardar = new Button
            {
                Text = "Guardar",
                Font = fText,
                BackColor = azul,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(480, 95),
                Size = new Size(100, 30)
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += (s, e) => GuardarAutobus();

            btnMostrar = new Button
            {
                Text = "Mostrar",
                Font = fText,
                BackColor = azul,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(590, 95),
                Size = new Size(100, 30)
            };
            btnMostrar.FlatAppearance.BorderSize = 0;
            btnMostrar.Click += (s, e) => CargarAutobuses();

            btnLimpiar = new Button
            {
                Text = "Limpiar",
                Font = fText,
                BackColor = Color.Gainsboro,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(700, 95),
                Size = new Size(80, 30)
            };
            btnLimpiar.Click += (s, e) => LimpiarCampos();

            dgv = new DataGridView
            {
                Location = new Point(20, 140),
                Size = new Size(760, 320),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            btnVolver = new Button
            {
                Text = "Volver",
                Font = fText,
                BackColor = Color.DimGray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 470),
                Size = new Size(100, 30)
            };
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Click += (s, e) => { volverA?.Show(); Close(); };

            Controls.AddRange(new Control[] { lblTitulo, lblMarca, txtMarca, lblModelo, txtModelo,
                lblPlaca, txtPlaca, lblColor, txtColor, lblAnio, txtAnio,
                btnGuardar, btnMostrar, btnLimpiar, dgv, btnVolver });
        }

        private void GuardarAutobus()
        {
            if (string.IsNullOrWhiteSpace(txtMarca.Text) || string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtPlaca.Text) || string.IsNullOrWhiteSpace(txtColor.Text) ||
                string.IsNullOrWhiteSpace(txtAnio.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            if (!int.TryParse(txtAnio.Text, out int anio))
            {
                MessageBox.Show("Año inválido.");
                return;
            }

            try
            {
                bool guardado = autobusNeg.InsertarAutobus(
                    txtMarca.Text.Trim(),
                    txtModelo.Text.Trim(),
                    txtPlaca.Text.Trim(),
                    txtColor.Text.Trim(),
                    anio
                );

                if (guardado)
                {
                    MessageBox.Show("Autobús registrado correctamente.");
                    CargarAutobuses(); 
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("No se pudo guardar el autobús. Verifique los datos y la conexión.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void CargarAutobuses()
        {
            try
            {
                DataTable dt = autobusNeg.ObtenerAutobuses();
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar autobuses: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtPlaca.Clear();
            txtColor.Clear();
            txtAnio.Clear();
        }
    }
}
