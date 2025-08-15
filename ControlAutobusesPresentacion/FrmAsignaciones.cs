using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ControlAutobusesNegocio;

namespace ControlAutobusesPresentacion
{
    public class FrmAsignaciones : Form
    {
        
        private readonly AsignacionNegocio asignacionNeg = new AsignacionNegocio();
        private readonly ChoferNegocio choferNeg = new ChoferNegocio();
        private readonly AutobusNegocio autobusNeg = new AutobusNegocio();
        private readonly RutaNegocio rutaNeg = new RutaNegocio();

        
        private Form _volverA;
        private string _usuario = string.Empty;

        
        private ComboBox cboChofer;
        private ComboBox cboAutobus;
        private ComboBox cboRuta;
        private Button btnAsignar;
        private Button btnVolver;
        private DataGridView dgv;
        private Label lblChofer, lblAutobus, lblRuta, lblTitulo;

        
        public FrmAsignaciones()
        {
            InitializeComponent();
            CargarCombos();
            CargarAsignaciones();
        }

        public FrmAsignaciones(Form volverA) : this()
        {
            _volverA = volverA;
        }

        public FrmAsignaciones(Form volverA, string usuario) : this()
        {
            _volverA = volverA;
            _usuario = usuario ?? string.Empty;
        }

        
        private void InitializeComponent()
        {
            this.Text = "Asignaciones";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(760, 480);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var azul = Color.FromArgb(33, 97, 140);

            lblTitulo = new Label
            {
                Text = "Asignar Chofer • Autobús • Ruta",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = azul,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblChofer = new Label { Text = "Chofer:", Location = new Point(24, 60), AutoSize = true };
            cboChofer = new ComboBox
            {
                Location = new Point(90, 56),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            lblAutobus = new Label { Text = "Autobús:", Location = new Point(330, 60), AutoSize = true };
            cboAutobus = new ComboBox
            {
                Location = new Point(400, 56),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            lblRuta = new Label { Text = "Ruta:", Location = new Point(24, 96), AutoSize = true };
            cboRuta = new ComboBox
            {
                Location = new Point(90, 92),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnAsignar = new Button
            {
                Text = "Asignar",
                Location = new Point(330, 90),
                Size = new Size(220, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = azul,
                ForeColor = Color.White
            };
            btnAsignar.FlatAppearance.BorderSize = 0;
            btnAsignar.Click += BtnAsignar_Click;

            btnVolver = new Button
            {
                Text = "Volver",
                Location = new Point(24, 430),
                Size = new Size(80, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.DimGray,
                ForeColor = Color.White
            };
            btnVolver.Click += BtnVolver_Click;

            dgv = new DataGridView
            {
                Location = new Point(24, 140),
                Size = new Size(700, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.AddRange(new Control[] {
                lblTitulo, lblChofer, cboChofer, lblAutobus, cboAutobus, lblRuta, cboRuta, btnAsignar, dgv, btnVolver
            });
        }

        
        private void BtnVolver_Click(object sender, EventArgs e)
        {
            _volverA?.Show();
            this.Close();
        }

        private void BtnAsignar_Click(object sender, EventArgs e)
        {
            if (cboChofer.SelectedValue == null || cboAutobus.SelectedValue == null || cboRuta.SelectedValue == null)
            {
                MessageBox.Show("Seleccione chofer, autobús y ruta.");
                return;
            }

            int choferId = Convert.ToInt32(cboChofer.SelectedValue);
            int autobusId = Convert.ToInt32(cboAutobus.SelectedValue);
            int rutaId = Convert.ToInt32(cboRuta.SelectedValue);

            bool ok = asignacionNeg.InsertarAsignacion(choferId, autobusId, rutaId);

            if (ok)
            {
                MessageBox.Show("Asignación registrada.");
                CargarCombos();
                CargarAsignaciones();
            }
            else
            {
                MessageBox.Show("No se pudo registrar la asignación. Revise los datos o la conexión.");
            }
        }

        
        private void CargarCombos()
        {
            DataTable dtChofer = choferNeg.ObtenerDisponibles();
            cboChofer.DataSource = dtChofer;
            cboChofer.DisplayMember = dtChofer.Columns.Contains("NombreCompleto") ? "NombreCompleto" :
                                      dtChofer.Columns.Contains("Nombre") ? "Nombre" : dtChofer.Columns[1].ColumnName;
            cboChofer.ValueMember = dtChofer.Columns.Contains("IdChofer") ? "IdChofer" : dtChofer.Columns[0].ColumnName;

            DataTable dtBus = autobusNeg.ObtenerDisponibles();
            cboAutobus.DataSource = dtBus;
            cboAutobus.DisplayMember = dtBus.Columns.Contains("Placa") ? "Placa" : dtBus.Columns[1].ColumnName;
            cboAutobus.ValueMember = dtBus.Columns.Contains("IdAutobus") ? "IdAutobus" : dtBus.Columns[0].ColumnName;

            DataTable dtRuta = rutaNeg.ObtenerDisponibles();
            cboRuta.DataSource = dtRuta;
            cboRuta.DisplayMember = dtRuta.Columns.Contains("Nombre") ? "Nombre" : dtRuta.Columns[1].ColumnName;
            cboRuta.ValueMember = dtRuta.Columns.Contains("IdRuta") ? "IdRuta" : dtRuta.Columns[0].ColumnName;
        }

        private void CargarAsignaciones()
        {
            dgv.DataSource = asignacionNeg.ObtenerAsignaciones();
        }
    }
}

