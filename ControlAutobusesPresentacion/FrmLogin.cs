using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobusesPresentacion
{
    public class FrmLogin : Form
    {
        private Label lblSistema, lblTitulo, lblUsuario, lblContrasena, lblRol;
        private TextBox txtUsuario, txtContrasena;
        private ComboBox cmbRol;
        private Button btnIngresar, btnRegistrar;

        private string connectionString = @"Server=.\SQLEXPRESS02;Database=ControlAutobusesDB;Trusted_Connection=True;";

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Color azul = Color.FromArgb(33, 97, 140);
            Color grisClaro = Color.FromArgb(50, 50, 50); // fondo sólido para textbox
            Font fText = new Font("Segoe UI", 10, FontStyle.Italic);
            Font fTitulo = new Font("Segoe UI", 14, FontStyle.Bold | FontStyle.Italic);

            Text = "Login - Sistema de Control de Autobuses";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = azul;
            ClientSize = new Size(400, 320);

            lblSistema = new Label
            {
                Text = "Sistema de Control de Autobuses",
                Font = fTitulo,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 10)
            };

            lblTitulo = new Label
            {
                Text = "Iniciar Sesión",
                Font = fTitulo,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(130, 40)
            };

            lblUsuario = new Label { Text = "Usuario", AutoSize = true, Font = fText, ForeColor = Color.White, Location = new Point(30, 80) };
            txtUsuario = new TextBox
            {
                Font = fText,
                Location = new Point(120, 78),
                Width = 220,
                BackColor = grisClaro,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblContrasena = new Label { Text = "Contraseña", AutoSize = true, Font = fText, ForeColor = Color.White, Location = new Point(30, 120) };
            txtContrasena = new TextBox
            {
                Font = fText,
                Location = new Point(120, 118),
                Width = 220,
                UseSystemPasswordChar = true,
                BackColor = grisClaro,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblRol = new Label { Text = "Rol", AutoSize = true, Font = fText, ForeColor = Color.White, Location = new Point(30, 160) };
            cmbRol = new ComboBox
            {
                Font = fText,
                Location = new Point(120, 158),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = grisClaro,
                ForeColor = Color.White
            };
            cmbRol.Items.AddRange(new string[] { "Administrador", "Usuario" });
            cmbRol.SelectedIndex = 0;

            btnIngresar = new Button
            {
                Text = "Ingresar",
                Font = fText,
                BackColor = Color.White,
                ForeColor = azul,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(50, 220),
                Size = new Size(130, 35)
            };
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Click += BtnIngresar_Click;

            btnRegistrar = new Button
            {
                Text = "Registrar",
                Font = fText,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(220, 220),
                Size = new Size(130, 35)
            };
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Click += BtnRegistrar_Click;

            Controls.AddRange(new Control[]
            {
                lblSistema, lblTitulo, lblUsuario, txtUsuario, lblContrasena, txtContrasena, lblRol, cmbRol, btnIngresar, btnRegistrar
            });
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();
            string rol = cmbRol.SelectedItem.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ValidarUsuario", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Usuario", usuario);
                        cmd.Parameters.AddWithValue("@Contrasena", contrasena);

                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        conn.Close();

                        if (result != null)
                        {
                            string rolDB = result.ToString();
                            if (rolDB.Equals(rol, StringComparison.OrdinalIgnoreCase))
                            {
                                FrmPrincipal principal = new FrmPrincipal(usuario, rolDB);
                                principal.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Usuario, contraseña o rol incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Usuario, contraseña o rol incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar: " + ex.Message);
            }
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();
            string rol = cmbRol.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_RegistrarUsuario", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Usuario", usuario);
                        cmd.Parameters.AddWithValue("@Contrasena", contrasena);
                        cmd.Parameters.AddWithValue("@Rol", rol);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("Usuario registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtUsuario.Clear();
                        txtContrasena.Clear();
                        cmbRol.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
