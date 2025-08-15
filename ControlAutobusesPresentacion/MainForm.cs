using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobusesPresentacion
{
    public partial class MainForm : Form
    {
        private Button btnRegistrarUsuario;
        private Button btnAsignarChofer;
        private Label lblTitulo;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Control de Autobuses";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(600, 400);
            this.BackColor = Color.WhiteSmoke;

            lblTitulo = new Label();
            lblTitulo.Text = "Panel Principal";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DarkSlateGray;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(200, 30);
            this.Controls.Add(lblTitulo);

            btnRegistrarUsuario = new Button();
            btnRegistrarUsuario.Text = "Registrar Usuario";
            btnRegistrarUsuario.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            btnRegistrarUsuario.Size = new Size(200, 50);
            btnRegistrarUsuario.Location = new Point(200, 100);
            btnRegistrarUsuario.BackColor = Color.MediumSeaGreen;
            btnRegistrarUsuario.ForeColor = Color.White;
            btnRegistrarUsuario.FlatStyle = FlatStyle.Flat;
            btnRegistrarUsuario.Click += BtnRegistrarUsuario_Click;
            this.Controls.Add(btnRegistrarUsuario);

            btnAsignarChofer = new Button();
            btnAsignarChofer.Text = "Asignar Chofer";
            btnAsignarChofer.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            btnAsignarChofer.Size = new Size(200, 50);
            btnAsignarChofer.Location = new Point(200, 180);
            btnAsignarChofer.BackColor = Color.SteelBlue;
            btnAsignarChofer.ForeColor = Color.White;
            btnAsignarChofer.FlatStyle = FlatStyle.Flat;
            btnAsignarChofer.Click += BtnAsignarChofer_Click;
            this.Controls.Add(btnAsignarChofer);
        }

        private void BtnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            using (Form frmRegistro = new Form())
            {
                frmRegistro.Text = "Registrar Usuario";
                frmRegistro.Size = new Size(400, 300);
                frmRegistro.StartPosition = FormStartPosition.CenterParent;
                frmRegistro.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmRegistro.BackColor = Color.White;

                Label lblUsuario = new Label { Text = "Usuario:", Location = new Point(30, 40), AutoSize = true };
                TextBox txtUsuario = new TextBox { Location = new Point(120, 40), Width = 200 };

                Label lblClave = new Label { Text = "Contraseña:", Location = new Point(30, 90), AutoSize = true };
                TextBox txtClave = new TextBox { Location = new Point(120, 90), Width = 200, PasswordChar = '*' };

                Button btnGuardar = new Button
                {
                    Text = "Guardar",
                    Location = new Point(150, 150),
                    BackColor = Color.MediumSeaGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnGuardar.Click += (s, ev) =>
                {
                    MessageBox.Show("Usuario registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmRegistro.Close();
                };

                frmRegistro.Controls.Add(lblUsuario);
                frmRegistro.Controls.Add(txtUsuario);
                frmRegistro.Controls.Add(lblClave);
                frmRegistro.Controls.Add(txtClave);
                frmRegistro.Controls.Add(btnGuardar);

                frmRegistro.ShowDialog();
            }
        }

        private void BtnAsignarChofer_Click(object sender, EventArgs e)
        {
            using (Form frmAsignar = new Form())
            {
                frmAsignar.Text = "Asignar Chofer";
                frmAsignar.Size = new Size(400, 300);
                frmAsignar.StartPosition = FormStartPosition.CenterParent;
                frmAsignar.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmAsignar.BackColor = Color.White;

                Label lblChofer = new Label { Text = "Chofer:", Location = new Point(30, 40), AutoSize = true };
                ComboBox cbChofer = new ComboBox { Location = new Point(120, 40), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

                Label lblBus = new Label { Text = "Autobús:", Location = new Point(30, 90), AutoSize = true };
                ComboBox cbBus = new ComboBox { Location = new Point(120, 90), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

                Button btnGuardarAsignacion = new Button
                {
                    Text = "Asignar",
                    Location = new Point(150, 150),
                    BackColor = Color.SteelBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnGuardarAsignacion.Click += (s, ev) =>
                {
                    if (cbChofer.SelectedIndex >= 0 && cbBus.SelectedIndex >= 0)
                    {
                        MessageBox.Show("Chofer asignado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmAsignar.Close();
                    }
                    else
                    {
                        MessageBox.Show("Debe seleccionar un chofer y un autobús.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                frmAsignar.Controls.Add(lblChofer);
                frmAsignar.Controls.Add(cbChofer);
                frmAsignar.Controls.Add(lblBus);
                frmAsignar.Controls.Add(cbBus);
                frmAsignar.Controls.Add(btnGuardarAsignacion);

                frmAsignar.ShowDialog();
            }
        }
    }
}
